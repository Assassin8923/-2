using System.Globalization;
using System.Windows;

namespace DigitalAssetManager.Services
{
    public class LocalizationService : ILocalizationService
    {
        public event EventHandler? CultureChanged;

        public CultureInfo CurrentCulture { get; private set; } = new("uk-UA");

        public void SetCulture(string cultureName)
        {
            if (string.IsNullOrWhiteSpace(cultureName))
                return;

            try
            {
                CurrentCulture = new CultureInfo(cultureName);
            }
            catch (CultureNotFoundException)
            {
                return;
            }

            var langCode = cultureName.Split('-')[0].ToLower();
            var source = $"Resources/Strings.{langCode}.xaml";

            if (Application.Current != null)
            {
                var oldDict = Application.Current.Resources.MergedDictionaries
                    .FirstOrDefault(d => d.Source != null &&
                        d.Source.OriginalString.StartsWith("Resources/Strings."));

                if (oldDict != null)
                    Application.Current.Resources.MergedDictionaries.Remove(oldDict);

                var newDict = new ResourceDictionary { Source = new Uri(source, UriKind.Relative) };
                Application.Current.Resources.MergedDictionaries.Add(newDict);
            }

            CultureChanged?.Invoke(this, EventArgs.Empty);
        }

        public string GetString(string key)
        {
            try
            {
                var value = Application.Current?.TryFindResource(key);
                if (value is string strValue)
                    return strValue;
            }
            catch { }
            return $"[{key}]";
        }
    }
}
