namespace _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders
{
    public interface IDataHandler<T> where T : struct
    {
        public void ReadFrom(T? obj);
        public void WriteTo(ref T obj);
    }
}
