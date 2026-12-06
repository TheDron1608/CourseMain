using Newtonsoft.Json;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement.Serialization
{
    public sealed class JSONSerializer : ISerializer
    {
        private readonly JsonSerializerSettings _settings;

        public JSONSerializer(JsonSerializerSettings settings)
        {
            _settings = settings;
        }

        public T Deserialize<T>(string data) where T : ISaveData<T>
        {
            return JsonConvert.DeserializeObject<T>(data, _settings);
        }

        public string Serialize<T>(T data) where T : ISaveData<T>
        {
            return JsonConvert.SerializeObject(data, _settings);
        }
    }
}
