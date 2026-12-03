namespace Automoyka.App.ViewModels;

/// <summary>
/// Модель раздела-заглушки. Реальные экраны подключаются на этапах 5–8 плана работ.
/// </summary>
public class PlaceholderViewModel : ViewModelBase
{
    public PlaceholderViewModel(string title, string description)
    {
        Title = title;
        Description = description;
    }

    public string Title { get; }

    public string Description { get; }
}
