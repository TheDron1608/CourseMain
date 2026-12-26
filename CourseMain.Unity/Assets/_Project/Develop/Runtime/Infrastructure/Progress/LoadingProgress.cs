using System;

namespace _Project.Develop.Runtime.Infrastructure.Progress
{
    public class LoadingProgress : ILabelableProgress<float>
    {
        public Action<float> OnProgressChanged;
        public float CurrentProgress { get; private set; }
        public string LoadingLabel { get; private set; }

        public void Report(float value)
        {
            if (CurrentProgress != value)
            {
                CurrentProgress = value;
                OnProgressChanged?.Invoke(value);
            }
        }

        public void SetLabel(string label)
        {
            LoadingLabel = label;
        }
    }
}
