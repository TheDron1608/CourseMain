using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.UI.ViewManagement
{
    public sealed class UIRoot : MonoBehaviour
    {
        [field: SerializeField] public RectTransform WorldTrackedObjectsLayer { get; private set; }
        [field: SerializeField] public RectTransform HUDLayer { get; private set; }
    }
}
