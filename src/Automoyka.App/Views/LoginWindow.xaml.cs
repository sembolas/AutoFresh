using System.ComponentModel;
using System.Windows;
using Automoyka.App.ViewModels;

namespace Automoyka.App.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = _viewModel;

        PasswordBox.PasswordChanged += (_, _) => _viewModel.Password = PasswordBox.Password;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;

        Loaded += (_, _) => LoginBox.Focus();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(LoginViewModel.SignInSucceeded) && _viewModel.SignInSucceeded)
        {
            DialogResult = true;
        }
    }
}
