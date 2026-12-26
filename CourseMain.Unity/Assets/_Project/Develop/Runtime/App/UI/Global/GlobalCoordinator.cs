using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.UI.Coordinators;
using _Project.Develop.Runtime.Infrastructure.UI.Presenters;
using _Project.Develop.Runtime.Infrastructure.UI.ViewManagement;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.App.UI.Global
{
    public class GlobalCoordinator : ICoordinator
    {
        const string LOAD_LABEL = "Initializing global UI";

        private IViewFactory _viewFactory;
        private IPresenterFactory _presenterFactory;
        private GlobalUIRoot _globalUIRoot;

        public GlobalCoordinator(IViewFactory viewFactory, IPresenterFactory presenterFactory, GlobalUIRoot globalUIRoot)
        {
            _viewFactory = viewFactory;
            _presenterFactory = presenterFactory;
            _globalUIRoot = globalUIRoot;
        }

        public void Dispose()
        {
            
        }

        public UniTask InitializeAllAsync(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            if (progress is ILabelableProgress<float> labelableProgress) labelableProgress?.SetLabel(LOAD_LABEL);

            return UniTask.CompletedTask;
        }
    }
}
