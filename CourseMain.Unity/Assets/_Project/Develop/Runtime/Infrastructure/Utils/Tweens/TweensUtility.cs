using Cysharp.Threading.Tasks;
using PrimeTween;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.Utils.Tweens
{
    public static class TweensUtility
    {
        public static async UniTask ToUniTask(this Tween tween, bool completeOnCancel = false, CancellationToken cancelToken = default, IProgress<float> progress = null)
        {
            do
            {
                if (cancelToken.IsCancellationRequested)
                {
                    if (completeOnCancel)
                        tween.Complete();
                    else
                        tween.Stop();
                    cancelToken.ThrowIfCancellationRequested();
                }

                progress?.Report(tween.progress);
                await UniTask.Yield();
            }
            while (tween.isAlive);
        }

        public static async UniTask ToUniTask(this Sequence sequence, bool completeOnCancel = false, CancellationToken cancelToken = default, IProgress<float> progress = null)
        {
            do
            {
                if (cancelToken.IsCancellationRequested)
                {
                    if (completeOnCancel)
                        sequence.Complete();
                    else
                        sequence.Stop();
                    cancelToken.ThrowIfCancellationRequested();
                }

                progress?.Report(sequence.progress);
                await UniTask.Yield();
            }
            while (sequence.isAlive);
        }
    }
}
