namespace DigitalAssetManager.Services
{
    public interface INavigationService
    {
        void NavigateTo(string pageName, object? parameter = null);
        void GoBack();
        bool CanGoBack { get; }
    }
}
