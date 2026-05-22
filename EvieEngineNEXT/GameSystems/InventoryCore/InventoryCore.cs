using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using UnityEngine;
using Newtonsoft.Json;

namespace EvieEngineNEXT.GameSystems.InventoryCore
{
    public class InventoryCore : MonoBehaviour
    {
        public static InventoryCore instance;

        public bool useSingleton = false;

        [Header("Inventory Settings")] [SerializeReference]
        public InventorySlot[] slots;

        #region Singleton

        private void Awake()
        {
            if (!useSingleton) return;

            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
        }

        #endregion

        #region Get Item

        public InventorySlot GetItemFromID(string id)
        {
            return slots.FirstOrDefault(slot =>
                slot != null &&
                slot.itemID == id);
        }

        #endregion

        #region Add Item

        public InventorySlot AddItemFromID(string id)
        {
            return AddItemFromID(id, 1);
        }

        public InventorySlot AddItemFromID(string id, int count)
        {
            if (count <= 0)
            {
                Debug.LogWarning("Количество предметов должно быть больше 0.");
                return null;
            }

            InventorySlot slot = GetItemFromID(id);

            if (slot != null)
            {
                slot.count += count;
                return slot;
            }

            Debug.LogWarning($"Предмет с ID '{id}' не найден в инвентаре.");
            return null;
        }

        #endregion

        #region Has Item

        public bool HasItemFromID(string id)
        {
            return HasItemFromID(id, 1);
        }

        public bool HasItemFromID(string id, int count)
        {
            InventorySlot slot = GetItemFromID(id);

            if (slot == null)
                return false;

            return slot.count >= count;
        }

        #endregion

        #region Remove Item

        public bool RemoveItemFromID(string id)
        {
            return RemoveItemFromID(id, 1);
        }

        public bool RemoveItemFromID(string id, int count)
        {
            if (count <= 0)
            {
                Debug.LogWarning("Количество предметов должно быть больше 0.");
                return false;
            }

            InventorySlot slot = GetItemFromID(id);

            if (slot == null)
                return false;

            if (slot.count < count)
                return false;

            slot.count -= count;

            if (slot.count <= 0)
            {
                slot.itemID = null;
                slot.count = 0;
            }

            return true;
        }

        #endregion

        #region Save/Load

        [Serializable]
        private class InventorySaveData
        {
            public InventorySlot[] slots;
        }

        #region JSON

        public string ExportToJson(bool compressedJson = true)
        {
            InventorySaveData data = new()
            {
                slots = slots
            };

            JsonSerializerSettings settings = new()
            {
                TypeNameHandling = TypeNameHandling.Auto,
                Formatting = compressedJson
                    ? Formatting.None
                    : Formatting.Indented
            };

            return JsonConvert.SerializeObject(data, settings);
        }

        public void ImportFromJson(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                Debug.LogWarning("JSON пуст.");
                return;
            }

            JsonSerializerSettings settings = new()
            {
                TypeNameHandling = TypeNameHandling.Auto
            };

            InventorySaveData data =
                JsonConvert.DeserializeObject<InventorySaveData>(
                    json,
                    settings
                );

            if (data == null)
            {
                Debug.LogError("Не удалось загрузить инвентарь.");
                return;
            }

            slots = data.slots;
        }

        #endregion

        #region Base64

        public string ExportToBase64(bool useCompression = true)
        {
            string json = ExportToJson(true);

            byte[] jsonBytes = Encoding.UTF8.GetBytes(json);

            if (useCompression)
            {
                using MemoryStream output = new();

                using (GZipStream gzip =
                       new(output, CompressionMode.Compress))
                {
                    gzip.Write(jsonBytes, 0, jsonBytes.Length);
                }

                return Convert.ToBase64String(output.ToArray());
            }

            return Convert.ToBase64String(jsonBytes);
        }

        public void ImportFromBase64(
            string base64,
            bool useCompression = true)
        {
            if (string.IsNullOrEmpty(base64))
            {
                Debug.LogWarning("Base64 строка пустая.");
                return;
            }

            try
            {
                byte[] bytes = Convert.FromBase64String(base64);

                string json;

                if (useCompression)
                {
                    using MemoryStream input =
                        new(bytes);

                    using GZipStream gzip =
                        new(input, CompressionMode.Decompress);

                    using StreamReader reader =
                        new(gzip, Encoding.UTF8);

                    json = reader.ReadToEnd();
                }
                else
                {
                    json = Encoding.UTF8.GetString(bytes);
                }

                ImportFromJson(json);
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    $"Ошибка импорта Base64: {ex.Message}");
            }
        }

        #endregion

        #endregion
    }
}