# Digital Asset Manager

**Менеджер активів брендів** - WPF-додаток для організації, збереження та управління цифровими активами (смартфони, ноутбуки, планшети тощо).

## Вимоги

- Windows 10/11
- .NET 10.0 SDK
- Visual Studio 2022 (рекомендовано)

## Запуск

```bash
dotnet restore
dotnet run
```

Або відкрийте `.csproj` у Visual Studio 2022 та натисніть `F5`.

## Структура проєкту

```
DigitalAssetManager/
├── Models/              # Моделі даних
│   ├── BrandAsset.cs    # Модель брендового активу
│   ├── AssetCategory.cs # Модель категорії
│   └── DataStore.cs     # In-memory сховище даних
├── ViewModels/          # ViewModel (MVVM)
│   ├── BaseViewModel.cs
│   ├── RelayCommand.cs
│   ├── HomeViewModel.cs
│   ├── AssetListViewModel.cs
│   ├── AssetDetailViewModel.cs
│   └── SettingsViewModel.cs
├── Views/               # Сторінки (Pages)
│   ├── HomePage.xaml
│   ├── AssetListPage.xaml
│   ├── AssetDetailPage.xaml
│   └── SettingsPage.xaml
├── Services/            # Сервіси
│   ├── NavigationService.cs
│   ├── LocalizationService.cs
│   └── ThemeService.cs
├── Resources/           # Ресурси
│   ├── LightTheme.xaml  # Світла тема
│   ├── DarkTheme.xaml   # Темна тема
│   ├── Strings.uk.xaml  # Українська локалізація
│   └── Strings.en.xaml  # Англійська локалізація
├── App.xaml             # Корінь додатку
├── MainWindow.xaml      # Головне вікно
└── README.md
```

## Функціональність

### Обов'язкова
- WPF + C# + XAML
- MVVM архітектура (Model-View-ViewModel)
- 3 основні сторінки: Головна, Активи, Налаштування
- Навігація між сторінками (Frame + Page)
- CRUD-операції (створення, перегляд, редагування, видалення)
- ObservableCollection для списків
- Прив'язка даних (Data Binding) з INotifyPropertyChanged
- Валідація даних (обов'язкові поля, формати)
- Стилізація через ResourceDictionary
- Локалізація (українська + англійська)
- Пошук та фільтрація активів
- Git-репозиторій

### Опціональна
- Світла та темна теми оформлення
- Динамічне перемикання тем
- Глобальний обробник винятків
- Тіні та візуальні ефекти

## Технології

- **.NET 10.0** - платформа
- **WPF** - графічний інтерфейс
- **C# 13** - мова програмування
- **XAML** - розмітка
- **MVVM** - архітектурний патерн
