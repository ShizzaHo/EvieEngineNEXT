using UnityEngine;

namespace EvieEngineNEXT.Managers
{
    public enum SystemDirs
    {
        absolute,
        dataPath,
        directoryPath,
        persistentDataPath,
        temporaryCachePath,
        streamingAssetsPath,
        documents,
        desktop,
        downloads,
        userProfile,
        appDataRoaming,
        AppDataLocal,
    }
    
    [CreateAssetMenu(
        fileName = "New SaveLoad Settings",
        menuName = "Evie Engine NEXT/Managers/SaveLoad/Создать настройки"
    )]
    public class SaveLoadSettings : ScriptableObject
    {
        [Header("Настройки файловой системы")] 
        public string savesPath;
        public string defaultSaveName = "defaultSaveName";
        public string saveFileExtension = ".EENEXTSAVE";
        public SystemDirs useSystemDir;

        [Header("Шифрование")] 
        public bool needEncryption = true;
        public string encryptionKey;
    }
}