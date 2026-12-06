namespace _Project.Develop.Runtime.Infrastructure.DataManagement.Serialization
{
    public interface ISerializer
    {
        public string Serialize<T>(T data);
        public T Deserialize<T>(string data);
    }
}
