using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement.Serialization
{
    public sealed class JSONSerializer : ISerializer
    {
        const int SERIALIZER_VERSION = 1;

        private readonly JsonSerializerSettings _settings;

        public JSONSerializer(JsonSerializerSettings settings)
        {
            _settings = settings;
        }

        public T Deserialize<T>(string data)
        {
            if (data == null) return default;

            SaveDataWithVersion dataWithVersion = JsonConvert.DeserializeObject<SaveDataWithVersion>(data, _settings);

            if (dataWithVersion.Version != SERIALIZER_VERSION) Debug.LogWarning($"different versions of save({dataWithVersion.Version}) and current game({SERIALIZER_VERSION})");

            return dataWithVersion.Data.ToObject<T>();
        }

        public string Serialize<T>(T data)
        {
            if (data == null) return default;

            SaveDataWithVersion dataWithVersion = new();
            dataWithVersion.Version = SERIALIZER_VERSION;
            dataWithVersion.Data = JObject.FromObject(data);

            return JsonConvert.SerializeObject(dataWithVersion, _settings);
        }

        private struct SaveDataWithVersion
        {
            public int Version;
            public JObject Data;
        }
    }
}
