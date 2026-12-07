using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ZENTROX;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Title = "ZENTROX";
        ExtendsContentIntoTitleBar = true;
        SystemBackdrop = new Microsoft.UI.Xaml.Media.MicaBackdrop();
        ContentFrame.Navigate(typeof(LibraryPage));
    }

    private void NavSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem item)
            ContentFrame.Navigate(item.Tag switch
            {
                "Library" => typeof(LibraryPage),
                "Store" => typeof(StorePage),
                "Controls" => typeof(ControlsPage),
                "Settings" => typeof(SettingsPage),
                _ => typeof(LibraryPage)
            });
    }
}
