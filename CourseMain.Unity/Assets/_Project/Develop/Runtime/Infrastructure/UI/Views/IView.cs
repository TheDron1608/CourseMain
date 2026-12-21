namespace _Project.Develop.Runtime.Infrastructure.UI.Views
{
    public interface IView
    {
        public void Show();
        public void Hide();
        public string GetViewName();
    }
}
