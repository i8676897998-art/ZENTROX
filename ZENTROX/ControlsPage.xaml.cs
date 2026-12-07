using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace ZENTROX;

public sealed partial class ControlsPage : Page
{
    private ZentSettings _settings = new();
    private string? _capturingAction;
    private Button? _draggedButton;
    private Windows.Foundation.Point _dragOffset;

    public ControlsPage()
    {
        InitializeComponent();
        Loaded += PageLoaded;
    }

    private async void PageLoaded(object sender, RoutedEventArgs e)
    {
        _settings = await SettingsStore.LoadAsync();
        foreach (var pair in _settings.KeyBindings)
        {
            if (FindName(pair.Key + "Key") is Button button)
                button.Content = pair.Value;
        }

        SetInitialPosition(MoveButton, "Move", 30, 55);
        SetInitialPosition(ActionButton, "Action", 210, 115);
        SetInitialPosition(AimButton, "Aim", 340, 55);
    }

    private void SetInitialPosition(Button button, string id, double defaultX, double defaultY)
    {
        if (_settings.ControlPositions.TryGetValue(id, out var position))
        {
            Canvas.SetLeft(button, position.X);
            Canvas.SetTop(button, position.Y);
        }
        else
        {
            Canvas.SetLeft(button, defaultX);
            Canvas.SetTop(button, defaultY);
        }
    }

    private void BeginCapture(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string action) return;
        _capturingAction = action;
        CaptureStatus.Text = $"Нажмите клавишу для действия «{action}»…";
        KeyCaptureBox.Focus(FocusState.Programmatic);
    }

    private async void CaptureKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (_capturingAction is null) return;
        var key = e.Key == Windows.System.VirtualKey.Tab
            ? "Tab"
            : e.Key.ToString();
        _settings.KeyBindings[_capturingAction] = key;
        if (FindName(_capturingAction + "Key") is Button button)
            button.Content = key;
        _capturingAction = null;
        e.Handled = true;
        await SaveLayoutAsync();
        CaptureStatus.Text = "Назначение клавиши сохранено.";
    }

    private void ControlPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (sender is not Button button) return;
        _draggedButton = button;
        var point = e.GetCurrentPoint(ControlCanvas).Position;
        _dragOffset = new Windows.Foundation.Point(point.X - Canvas.GetLeft(button), point.Y - Canvas.GetTop(button));
        button.CapturePointer(e.Pointer);
        e.Handled = true;
    }

    private void ControlPointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (_draggedButton is null || !e.GetCurrentPoint(ControlCanvas).Properties.IsLeftButtonPressed) return;
        var point = e.GetCurrentPoint(ControlCanvas).Position;
        var maxX = Math.Max(0, ControlCanvas.ActualWidth - _draggedButton.ActualWidth);
        var maxY = Math.Max(0, ControlCanvas.ActualHeight - _draggedButton.ActualHeight);
        Canvas.SetLeft(_draggedButton, Math.Clamp(point.X - _dragOffset.X, 0, maxX));
        Canvas.SetTop(_draggedButton, Math.Clamp(point.Y - _dragOffset.Y, 0, maxY));
    }

    private async void ControlPointerReleased(object sender, PointerRoutedEventArgs e)
    {
        if (_draggedButton is null) return;
        _draggedButton.ReleasePointerCapture(e.Pointer);
        _draggedButton = null;
        await SaveLayoutAsync();
        CaptureStatus.Text = "Расположение кнопок сохранено.";
    }

    private async Task SaveLayoutAsync()
    {
        foreach (var button in new[] { MoveButton, ActionButton, AimButton })
        {
            var id = button.Tag?.ToString() ?? "";
            _settings.ControlPositions[id] = new ControlPosition
            {
                X = Canvas.GetLeft(button),
                Y = Canvas.GetTop(button)
            };
        }
        await SettingsStore.SaveAsync(_settings);
    }
}
