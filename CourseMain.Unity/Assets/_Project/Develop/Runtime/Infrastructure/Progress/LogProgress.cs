using _Project.Develop.Runtime.Infrastructure.Progress;
using UnityEngine;

namespace _Project.Infrastructure.Assets._Project.Develop.Runtime.Infrastructure.Progress
{

    public class LogProgress : ILabelableProgress<float>
    {
        private string _label = string.Empty;

        public void Report(float value)
        {
            Debug.Log($"{_label}: {(value * 100f).ToString("0")}%");
        }

        public void SetLabel(string label)
        {
            _label = label;
        }
    }
}
