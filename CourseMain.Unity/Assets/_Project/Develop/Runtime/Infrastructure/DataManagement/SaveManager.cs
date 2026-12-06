using _Project.Develop.Runtime.Infrastructure.DataManagement.Repository;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Serialization;
using Cysharp.Threading.Tasks;
using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement
{
    public class SaveManager
    {
        private ISerializer _serializer;
        private IDataRepository _repository;

        public SaveManager(ISerializer serializer, IDataRepository repository)
        {
            _serializer = serializer;
            _repository = repository;
        }

        public async UniTask SaveAsync<T>(T data)
        {
            if (data == null) throw new ArgumentNullException("data can not be null");

            string key = data.GetType().GetCustomAttribute<SavableDataAttribute>()?.Key ?? throw new InvalidOperationException("not found SavableDataAttribute attribute for object of type " + data.GetType());
            string serializedData = _serializer.Serialize(data);

            await _repository.WriteAsync(key, serializedData);
        }

        public async UniTask<(bool isLoaded, T result)> LoadAsync<T>(CancellationToken cancelToken)
        {
            string key = typeof(T).GetCustomAttribute<SavableDataAttribute>()?.Key ?? throw new InvalidOperationException("not found SavableDataAttribute attribute for object of type " + typeof(T));

            try
            {
                string serializedData = await _repository.ReadAsync(key, cancelToken);
                return (true, _serializer.Deserialize<T>(serializedData));
            }
            catch (TaskCanceledException)
            {
                return (false, default(T));
            }
            catch (Exception e)
            {
                Debug.LogError("data corrupted: " + e.Message);
                return (false, default(T));
            }
        }
    }
}
