using _Project.Develop.Runtime.Infrastructure.DataManagement;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using _Project.Develop.Runtime.Infrastructure.Progress;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;

namespace _Project.Infrastructure.Assets._Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders
{
    public class DataProvider<TData> where TData : struct
    {
        const string LOADING_TITLE = "Loading";
        const string SAVING_TITLE = "Saving";

        private SaveManager _saveManager;
        private IReadOnlyList<IDataHandler<TData>> _handlers;

        private TData? _data = null;

        public DataProvider(SaveManager saveManager, IReadOnlyList<IDataHandler<TData>> handlers)
        {
            _saveManager = saveManager;
            _handlers = handlers;
        }

        public async UniTask LoadAsync(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            if (progress is ILabelableProgress<float> labelableProgress) labelableProgress.SetLabel($"{LOADING_TITLE} {typeof(TData).Name}");

            (bool loaded, TData newData) = await _saveManager.LoadAsync<TData>(cancelToken, progress);

            _data = loaded ? newData : null;

            foreach (var handler in _handlers)
            {
                handler.ReadFrom(_data);
            }
        }

        public async UniTask SaveAsync(IProgress<float> progress = null)
        {
            if (progress is ILabelableProgress<float> labelableProgress) labelableProgress.SetLabel($"{SAVING_TITLE} {typeof(TData).Name}");

            TData saveData = _data ?? new();
            
            foreach (var handler in _handlers)
            {
                handler.WriteTo(ref saveData);
            }

            await _saveManager.SaveAsync(saveData, progress);
        }
    }
}
