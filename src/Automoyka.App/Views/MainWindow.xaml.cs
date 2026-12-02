using System.Windows;
using Automoyka.App.ViewModels;

namespace Automoyka.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
