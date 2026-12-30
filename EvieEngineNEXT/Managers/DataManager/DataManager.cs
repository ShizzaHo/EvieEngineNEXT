using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using UnityEngine;

namespace EvieEngineNEXT.Managers
{
    public class DataManager : MonoBehaviour
    {
        public static DataManager Instance { get; private set; }

        private Dictionary<string, object> values = new Dictionary<string, object>();
        private readonly TypeRegistry types = new TypeRegistry();
        private static readonly DataContracts Contracts = new DataContracts();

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

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public int Count => values.Count;

        public void SetData<T>(string key, T value)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                Debug.LogError("[DataManager] Key is null or empty.");
                return;
            }

            values[key] = value;
            if (value != null) types.Register(value.GetType());
        }

        public bool TryGetData<T>(string key, out T result)
        {
            result = default;
            if (key == null || !values.TryGetValue(key, out var value)) return false;
            if (value == null) return default(T) is null;
            if (!(value is T typed)) return false;
            result = typed;
            return true;
        }

        public T GetData<T>(string key)
        {
            if (TryGetData<T>(key, out var result)) return result;
            Debug.LogWarning($"[DataManager] Missing key or incompatible type: '{key}' ({typeof(T)}).");
            return default;
        }

        public bool HasData(string key) => key != null && values.ContainsKey(key);
        public bool RemoveData(string key) => key != null && values.Remove(key);
        public void Clear() => values.Clear();

        // Register trusted root types and polymorphic implementations before a cold import.
        public void RegisterType<T>() => types.Register(typeof(T));

        private JsonSerializer CreateSerializer() => new JsonSerializer
        {
            ContractResolver = Contracts,
            SerializationBinder = types,
            TypeNameHandling = TypeNameHandling.Auto,
            PreserveReferencesHandling = PreserveReferencesHandling.Objects,
            ObjectCreationHandling = ObjectCreationHandling.Replace,
            DateParseHandling = DateParseHandling.None,
            MaxDepth = 128
        };

        public string ExportDataToJSON()
        {
            try
            {
                var serializer = CreateSerializer();
                var items = new JArray();
                foreach (var pair in values)
                {
                    var type = pair.Value?.GetType();
                    var writer = new JTokenWriter();
                    serializer.Serialize(writer, pair.Value, type);
                    items.Add(new JObject
                    {
                        ["key"] = pair.Key,
                        ["type"] = type == null ? null : types.Register(type),
                        ["value"] = writer.Token
                    });
                }

                return new JObject { ["version"] = 2, ["items"] = items }.ToString(Formatting.None);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManager] Export failed: {ex.Message}");
                return null;
            }
        }

        public bool ImportDataFromJSON(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return false;
            try
            {
                using var reader = new JsonTextReader(new System.IO.StringReader(json))
                {
                    DateParseHandling = DateParseHandling.None,
                    MaxDepth = 128
                };
                var root = JObject.Load(reader, new JsonLoadSettings
                {
                    DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
                });
                if (reader.Read() || root["version"]?.Type != JTokenType.Integer ||
                    (int)root["version"] != 2 || !(root["items"] is JArray items)) return false;

                var serializer = CreateSerializer();
                var next = new Dictionary<string, object>();
                foreach (var item in items)
                {
                    if (item["key"]?.Type != JTokenType.String || item["value"] == null) return false;
                    string key = (string)item["key"];
                    if (string.IsNullOrWhiteSpace(key) || next.ContainsKey(key)) return false;

                    if (item["value"].Type == JTokenType.Null)
                    {
                        if (item["type"]?.Type != JTokenType.Null) return false;
                        next.Add(key, null);
                        continue;
                    }

                    if (item["type"]?.Type != JTokenType.String) return false;
                    var type = types.BindToType(null, (string)item["type"]);
                    var value = item["value"].ToObject(type, serializer);
                    if (value == null || value.GetType() != type) return false;
                    next.Add(key, value);
                }

                values = next;
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DataManager] Import failed: {ex.Message}");
                return false;
            }
        }

        // Never resolve arbitrary CLR names supplied by a JSON document.
        private sealed class TypeRegistry : ISerializationBinder
        {
            private readonly Dictionary<string, Type> known = new Dictionary<string, Type>();

            public TypeRegistry()
            {
                foreach (var type in new[] {
                    typeof(string), typeof(bool), typeof(char), typeof(byte), typeof(sbyte),
                    typeof(short), typeof(ushort), typeof(int), typeof(uint), typeof(long),
                    typeof(ulong), typeof(float), typeof(double), typeof(decimal), typeof(Guid),
                    typeof(DateTime), typeof(DateTimeOffset), typeof(TimeSpan), typeof(byte[]),
                    typeof(Vector2), typeof(Vector3), typeof(Vector4), typeof(Quaternion), typeof(Color)
                }) Register(type);
            }

            public string Register(Type type)
            {
                string name = type.FullName + ", " + type.Assembly.GetName().Name;
                known[name] = type;
                return name;
            }

            public void BindToName(Type type, out string assemblyName, out string typeName)
            {
                Register(type);
                assemblyName = type.Assembly.GetName().Name;
                typeName = type.FullName;
            }

            public Type BindToType(string assemblyName, string typeName)
            {
                string name = assemblyName == null ? typeName : typeName + ", " + assemblyName;
                if (known.TryGetValue(name, out var type)) return type;
                throw new JsonSerializationException($"Unregistered type: {name}");
            }
        }

        private sealed class DataContracts : DefaultContractResolver
        {
            protected override JsonContract CreateContract(Type type)
            {
                if (typeof(UnityEngine.Object).IsAssignableFrom(type) ||
                    typeof(Delegate).IsAssignableFrom(type) || typeof(MemberInfo).IsAssignableFrom(type))
                    throw new JsonSerializationException($"Store an ID instead of {type}.");
                return base.CreateContract(type);
            }

            protected override List<MemberInfo> GetSerializableMembers(Type type)
            {
                // Computed Unity properties such as Vector3.normalized recurse indefinitely.
                if (type == typeof(Vector2) || type == typeof(Vector3) || type == typeof(Vector4) ||
                    type == typeof(Quaternion) || type == typeof(Color))
                    return new List<MemberInfo>(type.GetFields(BindingFlags.Instance | BindingFlags.Public));
                return base.GetSerializableMembers(type);
            }
        }
    }
}
