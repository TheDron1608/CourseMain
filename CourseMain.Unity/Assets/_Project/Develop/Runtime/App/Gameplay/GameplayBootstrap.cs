using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplayBootstrap : ISceneBootstrap
    {
        const string INITIALIZE_LABEL = "Initializing gameplay";

        public void Boot()
        {

        }

        public async UniTask InitializeAsync(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            if (progress is ILabelableProgress<float> labelableProgress) labelableProgress.SetLabel(INITIALIZE_LABEL); 

            for (float i = 0; i <= 3; i += Time.deltaTime)
            {
                progress?.Report(i / 3f);
                await UniTask.WaitForEndOfFrame();
            }
        }
    }
}
