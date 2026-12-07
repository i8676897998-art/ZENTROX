using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System.Diagnostics;

namespace ZENTROX;

public sealed partial class SettingsPage : Page
{
    private ZentSettings _settings = new();
    private readonly Stopwatch _fpsClock = Stopwatch.StartNew();
    private int _renderedFrames;
    private bool _fpsSubscribed;

    public SettingsPage()
    {
        InitializeComponent();
        Loaded += PageLoaded;
        Unloaded += PageUnloaded;
    }

    private async void PageLoaded(object sender, RoutedEventArgs e)
    {
        _settings = await SettingsStore.LoadAsync();
        FpsLimitCombo.SelectedIndex = _settings.FpsLimit switch
        {
            30 => 0, 60 => 1, 120 => 2, 144 => 3, 240 => 4, 500 => 5, _ => 2
        };
        ResolutionCombo.SelectedIndex = _settings.Resolution switch
        {
            "1920 × 1080" => 1, "2560 × 1440" => 2, "Свое значение" => 3, _ => 0
        };
        FullscreenToggle.IsOn = _settings.Fullscreen;
        ShowFpsToggle.IsOn = _settings.ShowFps;
        UpdateFpsVisibility();
    }

    private void PageUnloaded(object sender, RoutedEventArgs e)
    {
        if (_fpsSubscribed)
        {
            CompositionTarget.Rendering -= OnRendering;
            _fpsSubscribed = false;
        }
    }

    private void UpdateFpsVisibility()
    {
        if (ShowFpsToggle.IsOn && !_fpsSubscribed)
        {
            _fpsClock.Restart();
            _renderedFrames = 0;
            CompositionTarget.Rendering += OnRendering;
            _fpsSubscribed = true;
        }
        else if (!ShowFpsToggle.IsOn && _fpsSubscribed)
        {
            CompositionTarget.Rendering -= OnRendering;
            _fpsSubscribed = false;
            FpsText.Text = "FPS: выключен";
        }
    }

    private void OnRendering(object? sender, object e)
    {
        _renderedFrames++;
        if (_fpsClock.ElapsedMilliseconds < 1000) return;

        var fps = _renderedFrames / _fpsClock.Elapsed.TotalSeconds;
        FpsText.Text = $"ZENTROX UI: {fps:0} FPS";
        _renderedFrames = 0;
        _fpsClock.Restart();
    }

    private void ShowFpsToggled(object sender, RoutedEventArgs e) => UpdateFpsVisibility();

    private async void SaveClicked(object sender, RoutedEventArgs e)
    {
        if (FpsLimitCombo.SelectedItem is ComboBoxItem fpsItem &&
            int.TryParse(fpsItem.Content?.ToString(), out var fpsLimit))
            _settings.FpsLimit = fpsLimit;

        if (ResolutionCombo.SelectedItem is ComboBoxItem resolutionItem)
            _settings.Resolution = resolutionItem.Content?.ToString() ?? "1280 × 720";

        _settings.Fullscreen = FullscreenToggle.IsOn;
        _settings.ShowFps = ShowFpsToggle.IsOn;

        try
        {
            await SettingsStore.SaveAsync(_settings);
            StatusText.Text = $"Сохранено в {SettingsStore.SettingsFilePath}";
        }
        catch (IOException ex)
        {
            StatusText.Text = $"Не удалось сохранить: {ex.Message}";
        }
    }
}
