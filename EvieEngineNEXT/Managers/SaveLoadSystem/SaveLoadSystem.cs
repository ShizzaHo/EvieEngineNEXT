using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace EvieEngineNEXT.Managers
{
    public class SaveLoadSystem : MonoBehaviour
    {
        [SerializeField] private SaveLoadSettings settings;
        
        #region Singleton

        public static SaveLoadSystem Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        #endregion

        #region Save / Load

        public bool Save(string saveName = "")
        {
            string path = GetSavePath(saveName);

            try
            {
                string directory =
                    Path.GetDirectoryName(path);

                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(
                        directory
                    );
                }

                string json =
                    DataManager.Instance
                        .ExportDataToJSON();

                if (string.IsNullOrEmpty(json))
                {
                    return false;
                }

                if (settings.needEncryption)
                {
                    json = Encrypt(
                        json,
                        settings.encryptionKey
                    );
                }

                File.WriteAllText(path, json);

                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    $"[SaveLoadSystem] Save Error: {ex}"
                );

                return false;
            }
        }

        public bool Load(string saveName = "")
        {
            string path = GetSavePath(saveName);

            try
            {
                if (!File.Exists(path))
                {
                    Debug.LogWarning(
                        $"[SaveLoadSystem] Save file not found: {path}"
                    );

                    return false;
                }

                string json =
                    File.ReadAllText(path);

                if (settings.needEncryption)
                {
                    json = Decrypt(
                        json,
                        settings.encryptionKey
                    );
                }

                return DataManager.Instance
                    .ImportDataFromJSON(json);
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    $"[SaveLoadSystem] Load Error: {ex}"
                );

                return false;
            }
        }

        public bool DeleteSave(string saveName = "")
        {
            string path = GetSavePath(saveName);

            try
            {
                if (!File.Exists(path))
                {
                    return false;
                }

                File.Delete(path);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    $"[SaveLoadSystem] Delete Error: {ex}"
                );

                return false;
            }
        }

        public bool SaveExists(string saveName = "")
        {
            return File.Exists(
                GetSavePath(saveName)
            );
        }

        #endregion

        #region Encryption

        private string Encrypt(
            string text,
            string password
        )
        {
            byte[] salt =
                Encoding.UTF8.GetBytes(
                    "EvieEngineNEXT_Salt"
                );

            using Aes aes = Aes.Create();

            using var key =
                new Rfc2898DeriveBytes(
                    password,
                    salt,
                    10000,
                    HashAlgorithmName.SHA256
                );

            aes.Key = key.GetBytes(32);
            aes.IV = key.GetBytes(16);

            using MemoryStream ms = new();

            using (CryptoStream cs =
                   new(
                       ms,
                       aes.CreateEncryptor(),
                       CryptoStreamMode.Write))
            {
                byte[] bytes =
                    Encoding.UTF8.GetBytes(text);

                cs.Write(bytes, 0, bytes.Length);
            }

            return Convert.ToBase64String(
                ms.ToArray()
            );
        }

        private string Decrypt(
            string encryptedText,
            string password
        )
        {
            byte[] salt =
                Encoding.UTF8.GetBytes(
                    "EvieEngineNEXT_Salt"
                );

            using Aes aes = Aes.Create();

            using var key =
                new Rfc2898DeriveBytes(
                    password,
                    salt,
                    10000,
                    HashAlgorithmName.SHA256
                );

            aes.Key = key.GetBytes(32);
            aes.IV = key.GetBytes(16);

            byte[] encryptedBytes =
                Convert.FromBase64String(
                    encryptedText
                );

            using MemoryStream ms =
                new(encryptedBytes);

            using CryptoStream cs =
                new(
                    ms,
                    aes.CreateDecryptor(),
                    CryptoStreamMode.Read
                );

            using StreamReader sr =
                new(cs);

            return sr.ReadToEnd();
        }

        #endregion

        #region Path

        private string GetSavePath(
            string saveName = ""
        )
        {
            string fileName =
                string.IsNullOrWhiteSpace(saveName)
                    ? settings.defaultSaveName
                    : saveName;

            fileName += settings.saveFileExtension;

            return Path.Combine(
                GetBasePath(),
                fileName
            );
        }

        private string GetBasePath()
        {
            if (
                settings.useSystemDir ==
                SystemDirs.absolute
            )
            {
                return settings.savesPath;
            }

            string cleanPath =
                settings.savesPath
                    .TrimStart('/', '\\');

            string systemPath =
                settings.useSystemDir switch
                {
                    SystemDirs.dataPath =>
                        Application.dataPath,

                    SystemDirs.directoryPath =>
                        Directory
                            .GetCurrentDirectory(),

                    SystemDirs.persistentDataPath =>
                        Application
                            .persistentDataPath,

                    SystemDirs.temporaryCachePath =>
                        Application
                            .temporaryCachePath,

                    SystemDirs.streamingAssetsPath =>
                        Application
                            .streamingAssetsPath,

                    SystemDirs.documents =>
                        Environment
                            .GetFolderPath(
                                Environment
                                    .SpecialFolder
                                    .MyDocuments
                            ),

                    SystemDirs.desktop =>
                        Environment
                            .GetFolderPath(
                                Environment
                                    .SpecialFolder
                                    .Desktop
                            ),

                    SystemDirs.downloads =>
                        Path.Combine(
                            Environment
                                .GetFolderPath(
                                    Environment
                                        .SpecialFolder
                                        .UserProfile
                                ),
                            "Downloads"
                        ),

                    SystemDirs.userProfile =>
                        Environment
                            .GetFolderPath(
                                Environment
                                    .SpecialFolder
                                    .UserProfile
                            ),

                    SystemDirs.appDataRoaming =>
                        Environment
                            .GetFolderPath(
                                Environment
                                    .SpecialFolder
                                    .ApplicationData
                            ),

                    SystemDirs.AppDataLocal =>
                        Environment
                            .GetFolderPath(
                                Environment
                                    .SpecialFolder
                                    .LocalApplicationData
                            ),

                    _ =>
                        Application
                            .persistentDataPath
                };

            return Path.Combine(
                systemPath,
                cleanPath
            );
        }

        #endregion
    }
}