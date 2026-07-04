using System.Windows.Controls;

namespace DigitalAssetManager.Services
{
    public class NavigationService : INavigationService
    {
        private readonly Frame _frame;
        private readonly Dictionary<string, Func<object?, Page>> _pageFactories;

        public NavigationService(Frame frame)
        {
            _frame = frame;
            _pageFactories = new Dictionary<string, Func<object?, Page>>();
        }

        public void RegisterPage(string name, Func<object?, Page> factory)
        {
            _pageFactories[name] = factory;
        }

        public void NavigateTo(string pageName, object? parameter = null)
        {
            if (_pageFactories.TryGetValue(pageName, out var factory))
            {
                var page = factory(parameter);
                _frame.Navigate(page);
            }
        }

        public void GoBack()
        {
            if (_frame.CanGoBack)
                _frame.GoBack();
        }

        public bool CanGoBack => _frame.CanGoBack;
    }
}
