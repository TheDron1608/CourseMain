using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.UI.Views
{
    public abstract class AbstractView : MonoBehaviour, IView
    {
        public string GetViewName()
        {
            return gameObject.name;
        }

        public virtual void Hide()
        {
            gameObject.SetActive(false);
        }

        public virtual void Show()
        {
            gameObject.SetActive(true);
        }
    }
}
