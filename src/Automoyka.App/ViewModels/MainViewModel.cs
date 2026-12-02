namespace Automoyka.App.ViewModels;

public class MainViewModel : ViewModelBase
{
    public string ApplicationTitle => "АС «Автомойка»";

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    private string _statusMessage = "Готово";
}
