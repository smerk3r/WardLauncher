using System.Windows;
using System.Windows.Controls;
using WardLauncher.Models;
using WardLauncher.Services;

namespace WardLauncher;

public partial class MainWindow : Window
{
    private readonly SettingsService _store = new();
    private readonly LocalizationService _loc = new();
    private readonly JavaRuntimeService _java = new();
    private LauncherSettings _settings;

    public MainWindow()
    {
        InitializeComponent();
        _settings = _store.Load();
        FolderText.Text = _settings.GameDirectory;
        LanguageBox.SelectedIndex = _settings.Language switch { "en" => 1, "et" => 2, _ => 0 };
        VersionBox.SelectedIndex = _settings.SelectedVersion == "1.21.11" ? 1 : 0;
    }

    private void Save() => _store.Save(_settings);

    private string SelectedMinecraftVersion =>
        VersionBox.SelectedItem is ComboBoxItem item && item.Tag is string version ? version : "release";

    private async Task<string> InstallJavaForSelectedVersionAsync()
    {
        var version = SelectedMinecraftVersion;
        var major = JavaRuntimeService.GetRequiredMajor(version);
        var progress = new Progress<string>(message => StatusText.Text = message);
        return await _java.EnsureRuntimeAsync(_settings.GameDirectory, major, progress);
    }

    private async void InstallJava_Click(object sender, RoutedEventArgs e)
    {
        InstallJavaButton.IsEnabled = false;
        PlayButton.IsEnabled = false;
        try
        {
            var javaPath = await InstallJavaForSelectedVersionAsync();
            var detected = await _java.GetVersionAsync(javaPath);
            StatusText.Text = $"Java установлена: {javaPath}";
            MessageBox.Show($"Java готова для Minecraft.\\n\\nФайл: {javaPath}\\n\\n{detected.Trim()}",
                "WardLauncher — Java", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            StatusText.Text = "Не удалось установить Java.";
            MessageBox.Show($"Ошибка установки Java:\\n{ex.Message}", "WardLauncher",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            InstallJavaButton.IsEnabled = true;
            PlayButton.IsEnabled = true;
        }
    }

    private void Home_Click(object s, RoutedEventArgs e)
    {
        PageTitle.Text = _loc.Get(_settings.Language, "home");
        StatusText.Text = _loc.Get(_settings.Language, "ready");
    }

    private void Versions_Click(object s, RoutedEventArgs e)
    {
        PageTitle.Text = _loc.Get(_settings.Language, "versions");
        StatusText.Text = "Установка версий Minecraft — следующий этап разработки.";
    }

    private void Mods_Click(object s, RoutedEventArgs e)
    {
        PageTitle.Text = _loc.Get(_settings.Language, "mods");
        StatusText.Text = "Управление модами будет связано с игровыми профилями.";
    }

    private void Settings_Click(object s, RoutedEventArgs e)
    {
        PageTitle.Text = _loc.Get(_settings.Language, "settings");
        var folder = FolderPicker.Pick(this, _settings.GameDirectory);
        if (folder != null)
        {
            _settings.GameDirectory = folder;
            FolderText.Text = folder;
            Save();
        }
    }

    private void Account_Click(object s, RoutedEventArgs e)
    {
        PageTitle.Text = _loc.Get(_settings.Language, "account");
        MessageBox.Show("Для настоящей авторизации Ely.by требуется зарегистрировать OAuth-приложение и настроить Client ID. Секреты не следует помещать в исходный код.",
            "Ely.by", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Language_Changed(object s, SelectionChangedEventArgs e)
    {
        if (!IsInitialized || LanguageBox.SelectedItem is not ComboBoxItem item || item.Tag is not string lang)
            return;

        _settings.Language = lang;
        Save();
        PageTitle.Text = _loc.Get(lang, "home");
        StatusText.Text = _loc.Get(lang, "ready");
        PlayButton.Content = "▶   " + _loc.Get(lang, "play");
    }

    private async void Play_Click(object s, RoutedEventArgs e)
    {
        _settings.SelectedVersion = SelectedMinecraftVersion;
        Save();
        PlayButton.IsEnabled = false;
        InstallJavaButton.IsEnabled = false;
        try
        {
            var javaPath = await InstallJavaForSelectedVersionAsync();
            StatusText.Text = "Java готова. Подключение загрузчика Minecraft — следующий этап.";
            MessageBox.Show($"Подходящая Java установлена и готова к использованию:\\n{javaPath}\\n\\nСам запуск Minecraft пока ещё не подключён.",
                "WardLauncher", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            StatusText.Text = "Не удалось подготовить Java.";
            MessageBox.Show($"Ошибка: {ex.Message}", "WardLauncher", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            PlayButton.IsEnabled = true;
            InstallJavaButton.IsEnabled = true;
        }
    }
}
