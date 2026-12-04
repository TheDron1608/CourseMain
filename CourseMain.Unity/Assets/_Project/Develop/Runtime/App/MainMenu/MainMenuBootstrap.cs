using _Project.Develop.Runtime.Infrastructure.Progress;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace Assets._Project.Develop.Runtime.App.MainMenu
{
    public class MainMenuBootstrap : ISceneBootstrap
    {
        const string INITIALIZE_LABEL = "Initializing main menu";

        public void Boot()
        {

        }

        public async UniTask InitializeAsync(CancellationToken cancelToken, IProgress<float> progress = null)
        {
            if (progress is ILabelableProgress<float> labelableProgress) labelableProgress.SetLabel(INITIALIZE_LABEL);

            for (float i = 0; i <= 5; i += 1)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(1));
                progress?.Report(i / 5);
            }
        }
    }
}
