using Microsoft.UI.Xaml.Controls;

namespace ZENTROX;

public sealed partial class SettingsPage : Page
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private void SaveClicked(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        StatusText.Text = "Настройки сохранены";
    }
}
