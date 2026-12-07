using _Project.Develop.Runtime.Infrastructure.DataManagement;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;

namespace _Project.Infrastructure.Assets._Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders
{
    public class DataProvider<TData> where TData : struct
    {
        private SaveManager _saveManager;
        private IReadOnlyList<IDataHandler<TData>> _handlers;

        private TData? _data = null;

        public DataProvider(SaveManager saveManager, IReadOnlyList<IDataHandler<TData>> handlers)
        {
            _saveManager = saveManager;
            _handlers = handlers;
        }

        public async UniTask LoadAsync(CancellationToken cancelToken)
        {
            (bool loaded, TData newData) = await _saveManager.LoadAsync<TData>(cancelToken);

            _data = loaded ? newData : null;

            foreach (var handler in _handlers)
            {
                handler.WriteTo(_data);
            }
        }

        public async UniTask SaveAsync()
        {
            TData saveData = _data ?? new();
            
            foreach (var handler in _handlers)
            {
                handler.WriteTo(saveData);
            }

            await _saveManager.SaveAsync(saveData);
        }
    }
}
