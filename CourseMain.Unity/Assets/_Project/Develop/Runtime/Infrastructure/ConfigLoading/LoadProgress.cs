using System;

namespace _Project.Develop.Runtime.Infrastructure.ConfigLoading
{
    public class LoadProgress : IProgress<float>
    {
        const string LOADED_MESSAGE = "Loaded";

        public float ProgressValue { get; private set; } = 0f;

        public void Report(float value)
        {
            ProgressValue = value;
        }

        public string GetProgressMessage()
        {
            return ProgressValue >= 1f ? LOADED_MESSAGE : (ProgressValue * 100f).ToString("0") + '%';
        }
    }
}
