using System.Globalization;

namespace DigitalAssetManager.Services
{
    public interface ILocalizationService
    {
        CultureInfo CurrentCulture { get; }
        event EventHandler? CultureChanged;
        void SetCulture(string cultureName);
        string GetString(string key);
    }
}
