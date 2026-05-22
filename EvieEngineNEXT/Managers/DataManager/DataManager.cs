using System;
using System.Collections.Generic;
using UnityEngine;

namespace EvieEngineNEXT.Managers
{

    [Serializable]
    public class DataWrapper
    {
        public string value;
    }

    public class DataManager : MonoBehaviour
    {
        #region Singleton

        public static DataManager Instance { get; private set; }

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

        #region Variables

        private readonly Dictionary<string, object> dataStorage = new();

        #endregion

        #region Data Management

        /// <summary>
        /// Добавляет или заменяет данные.
        /// </summary>
        public void SetData<T>(string key, T value)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                Debug.LogError("[DataManager] Key is null or empty.");
                return;
            }

            dataStorage[key] = value;
        }

        /// <summary>
        /// Получает данные.
        /// </summary>
        public T GetData<T>(string key)
        {
            if (!dataStorage.TryGetValue(key, out object value))
            {
                Debug.LogWarning($"[DataManager] Key '{key}' not found.");
                return default;
            }

            if (value is T typedValue)
            {
                return typedValue;
            }

            Debug.LogError(
                $"[DataManager] Type mismatch for key '{key}'. " +
                $"Stored type: {value.GetType().Name}, Requested type: {typeof(T).Name}"
            );

            return default;
        }

        /// <summary>
        /// Проверяет наличие данных.
        /// </summary>
        public bool HasData(string key)
        {
            return dataStorage.ContainsKey(key);
        }

        /// <summary>
        /// Удаляет данные.
        /// </summary>
        public bool RemoveData(string key)
        {
            return dataStorage.Remove(key);
        }

        #endregion

        #region JSON

        public string ExportDataToJSON()
        {
            try
            {
                SerializableData data = new()
                {
                    items = new List<DataItem>()
                };

                foreach (var pair in dataStorage)
                {
                    DataWrapper wrapper = new()
                    {
                        value = pair.Value?.ToString()
                    };

                    data.items.Add(new DataItem
                    {
                        key = pair.Key,
                        type = pair.Value
                            .GetType()
                            .AssemblyQualifiedName,

                        json = JsonUtility
                            .ToJson(wrapper)
                    });
                }

                return JsonUtility.ToJson(
                    data,
                    true
                );
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    $"[DataManager] Export error: {ex}"
                );

                return null;
            }
        }

        public bool ImportDataFromJSON(
            string json
        )
        {
            try
            {
                if (string.IsNullOrWhiteSpace(json))
                {
                    return false;
                }

                SerializableData data =
                    JsonUtility.FromJson
                        <SerializableData>(json);

                if (data == null)
                {
                    return false;
                }

                dataStorage.Clear();

                foreach (var item in data.items)
                {
                    Type type =
                        Type.GetType(item.type);

                    if (type == null)
                    {
                        continue;
                    }

                    DataWrapper wrapper =
                        JsonUtility.FromJson
                            <DataWrapper>(
                                item.json
                            );

                    object value =
                        ConvertValue(
                            wrapper.value,
                            type
                        );

                    dataStorage[item.key] =
                        value;
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    $"[DataManager] Import error: {ex}"
                );

                return false;
            }
        }

        private object ConvertValue(
            string value,
            Type type
        )
        {
            if (type == typeof(string))
                return value;

            if (type == typeof(int))
                return int.Parse(value);

            if (type == typeof(float))
                return float.Parse(value);

            if (type == typeof(double))
                return double.Parse(value);

            if (type == typeof(bool))
                return bool.Parse(value);

            if (type == typeof(long))
                return long.Parse(value);

            if (type == typeof(short))
                return short.Parse(value);

            if (type.IsEnum)
                return Enum.Parse(type, value);

            return JsonUtility.FromJson(
                value,
                type
            );
        }

        #endregion

        #region Save Classes

        [Serializable]
        private class SerializableData
        {
            public List<DataItem> items;
        }

        [Serializable]
        private class DataItem
        {
            public string key;
            public string type;
            public string json;
        }

        [Serializable]
        private class Wrapper
        {
            public object value;

            public Wrapper(object value)
            {
                this.value = value;
            }
        }

        #endregion
    }
}