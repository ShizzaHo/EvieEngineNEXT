using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System.Collections.Generic;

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
            if (string.IsNullOrWhiteSpace(id)) return null;
            return slots?.FirstOrDefault(slot =>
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
            if (slots == null || string.IsNullOrWhiteSpace(id) || count <= 0) return null;
            var slot = GetItemFromID(id);
            if (slot != null)
            {
                if (slot.count < 0 || slot.count > int.MaxValue - count) return null;
                slot.count += count;
                return slot;
            }

            int index = Array.FindIndex(slots, s => s == null ||
                (string.IsNullOrWhiteSpace(s.itemID) && s.count == 0));
            if (index < 0) return null;

            return slots[index] = new InventorySlot { itemID = id, count = count };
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

            return count > 0 && slot.count >= count;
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

        // Only accept slot types used by this project, including legacy $type saves.
        private sealed class SlotBinder : ISerializationBinder
        {
            public Type BindToType(string assemblyName, string typeName)
            {
                if (typeName == typeof(InventorySlot).FullName) return typeof(InventorySlot);
                if (typeName == typeof(InventorySlotTest).FullName) return typeof(InventorySlotTest);
                throw new JsonSerializationException("Unknown inventory slot type.");
            }

            public void BindToName(Type type, out string assemblyName, out string typeName)
            {
                assemblyName = type.Assembly.GetName().Name;
                typeName = type.FullName;
            }
        }

        public void ImportFromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return;
            try
            {
                var root = JObject.Parse(json, new JsonLoadSettings
                {
                    DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
                });
                if (!(root["slots"] is JArray rows) || (rows.Count == 0 && slots?.Length > 0))
                    throw new JsonSerializationException("Missing or empty slots.");

                var serializer = JsonSerializer.Create(new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Auto,
                    SerializationBinder = new SlotBinder(),
                    MissingMemberHandling = MissingMemberHandling.Error
                });
                var next = new InventorySlot[rows.Count];
                var seen = new HashSet<string>();
                for (int i = 0; i < rows.Count; i++)
                {
                    var row = rows[i];
                    if (row.Type == JTokenType.Null) continue;
                    if (!(row is JObject obj) || obj["count"]?.Type != JTokenType.Integer ||
                        !(obj["itemID"]?.Type is JTokenType.String or JTokenType.Null))
                        throw new JsonSerializationException($"Invalid slot {i}.");

                    var slot = obj.ToObject<InventorySlot>(serializer);
                    if (slot == null || slot.count < 0 ||
                        (string.IsNullOrWhiteSpace(slot.itemID) ? slot.count != 0 : !seen.Add(slot.itemID)))
                        throw new JsonSerializationException($"Invalid item or duplicate ID at slot {i}.");
                    next[i] = slot;
                }
                slots = next;
            }
            catch (Exception ex) when (ex is JsonException || ex is OverflowException || ex is FormatException || ex is ArgumentException)
            {
                Debug.LogWarning($"Inventory import rejected: {ex.Message}");
            }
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