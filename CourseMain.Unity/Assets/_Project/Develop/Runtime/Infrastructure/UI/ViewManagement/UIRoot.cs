using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.UI.ViewManagement
{
    public sealed class UIRoot : MonoBehaviour
    {
        [field: SerializeField] public RectTransform WorldTrackedObjectsLayer { get; private set; }
        [field: SerializeField] public RectTransform HUDLayer { get; private set; }
        [field: SerializeField] public RectTransform PopupLayer { get; private set; }
        [field: SerializeField] public RectTransform LoadingScreenLayer { get; private set; }
        [field: SerializeField] public RectTransform ErrorPopupLayer { get; private set; }
    }
}
