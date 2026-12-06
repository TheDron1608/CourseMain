namespace _Project.Develop.Runtime.Infrastructure.DataManagement.Serialization
{
    public interface ISerializer
    {
        public string Serialize<T>(T data) where T : ISaveData<T>;
        public T Deserialize<T>(string data) where T : ISaveData<T>;
    }
}
