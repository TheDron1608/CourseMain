using _Project.Develop.Runtime.Infrastructure.DataManagement.Repository;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Serialization;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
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

        public async UniTask SaveAsync<T>(T data, IProgress<float> progress = null)
        {
            if (data == null) throw new ArgumentNullException("data can not be null");

            string key = data.GetType().GetCustomAttribute<SavableDataAttribute>()?.Key ?? throw new InvalidOperationException("not found SavableDataAttribute attribute for object of type " + data.GetType());
            string serializedData = _serializer.Serialize(data);

            await _repository.WriteAsync(key, serializedData, progress);
        }

        public async UniTask<(bool isLoaded, T result)> LoadAsync<T>(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            string key = typeof(T).GetCustomAttribute<SavableDataAttribute>()?.Key ?? throw new InvalidOperationException("not found SavableDataAttribute attribute for object of type " + typeof(T));

            try
            {
                string serializedData = await _repository.ReadAsync(key, cancelToken, progress);
                try
                {
                    return (true, _serializer.Deserialize<T>(serializedData));
                }
                catch (JsonReaderException)
                {
                    Debug.LogWarning("save file corrupted, trying to load backup file");

                    string serializedBackupData = await _repository.ReadBackupAsync(key, cancelToken, progress);

                    try
                    {
                        return (true, _serializer.Deserialize<T>(serializedBackupData));
                    }
                    catch (JsonReaderException)
                    {
                        Debug.LogError("save file and backup file are corrupted");
                        return (false, default(T));
                    }
                }
            }
            catch (TaskCanceledException)
            {
                return (false, default(T));
            }
        }
    }
}
