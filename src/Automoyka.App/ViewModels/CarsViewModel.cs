using System.Collections.ObjectModel;
using System.Windows.Input;
using Automoyka.App.Infrastructure;
using Automoyka.Core.Enums;
using Automoyka.Core.Interfaces;
using Automoyka.Core.Models;
using Automoyka.Core.Validation;

namespace Automoyka.App.ViewModels;

/// <summary>
/// Раздел «Автомобили»: поиск по госномеру или владельцу, изменение
/// госномера, модели и владельца, удаление (ТЗ 4.4, этап 5 плана работ).
/// </summary>
public class CarsViewModel : ViewModelBase
{
    private readonly ICarService _cars;
    private readonly IClientService _clients;
    private readonly IPermissionService _permissions;

    private string _searchQuery = string.Empty;
    private Car? _selectedCar;
    private Client? _selectedOwner;
    private Brand? _selectedBrand;
    private Model? _selectedModel;
    private string _plateNumber = string.Empty;
    private bool _isEditing;
    private bool _isBusy;
    private string _errorMessage = string.Empty;

    public CarsViewModel(ICarService cars, IClientService clients, IPermissionService permissions)
    {
        _cars = cars;
        _clients = clients;
        _permissions = permissions;

        SearchCommand = new RelayCommand(async _ => await SearchAsync(), _ => !IsBusy);
        EditCommand = new RelayCommand(async _ => await StartEditAsync(),
            _ => CanManageCars && SelectedCar is not null && !IsBusy && !IsEditing);
        SaveCommand = new RelayCommand(async _ => await SaveAsync(), _ => IsEditing && !IsBusy);
        CancelCommand = new RelayCommand(_ => CancelEdit(), _ => IsEditing && !IsBusy);
        DeleteCommand = new RelayCommand(async _ => await DeleteAsync(),
            _ => CanManageCars && SelectedCar is not null && !IsBusy && !IsEditing);

        _ = InitializeAsync();
    }

    public string Title => "Автомобили";
    public string Description => "Госномер, марка, модель и владелец автомобиля.";

    /// <summary>Изменение и удаление автомобилей доступно оператору и администратору.</summary>
    public bool CanManageCars => _permissions.Has(AppPermission.ManageCars);

    private ObservableCollection<Car> _carList = new();
    private ObservableCollection<Brand> _brandList = new();
    private ObservableCollection<Model> _modelList = new();
    private ObservableCollection<Client> _ownerList = new();

    public ObservableCollection<Car> Cars { get => _carList; private set => SetProperty(ref _carList, value); }
    public ObservableCollection<Brand> Brands { get => _brandList; private set => SetProperty(ref _brandList, value); }
    public ObservableCollection<Model> Models { get => _modelList; private set => SetProperty(ref _modelList, value); }
    public ObservableCollection<Client> Owners { get => _ownerList; private set => SetProperty(ref _ownerList, value); }

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (SetProperty(ref _searchQuery, value))
                _ = SearchAsync();
        }
    }

    public Car? SelectedCar
    {
        get => _selectedCar;
        set
        {
            if (SetProperty(ref _selectedCar, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    public bool IsEditing
    {
        get => _isEditing;
        private set
        {
            if (SetProperty(ref _isEditing, value))
            {
                OnPropertyChanged(nameof(IsViewing));
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public bool IsViewing => !IsEditing;

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (SetProperty(ref _errorMessage, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    /// <summary>Сколько автомобилей найдено (подпись под списком).</summary>
    public string ResultSummary => Cars.Count == 0
        ? "Автомобили не найдены"
        : $"Найдено автомобилей: {Cars.Count}";

    // --- Поля формы редактирования ---

    public string PlateNumber { get => _plateNumber; set => SetProperty(ref _plateNumber, value); }

    public Client? SelectedOwner { get => _selectedOwner; set => SetProperty(ref _selectedOwner, value); }

    public Brand? SelectedBrand
    {
        get => _selectedBrand;
        set
        {
            if (SetProperty(ref _selectedBrand, value))
                _ = LoadModelsAsync();
        }
    }

    public Model? SelectedModel { get => _selectedModel; set => SetProperty(ref _selectedModel, value); }

    // --- Команды ---

    public ICommand SearchCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand DeleteCommand { get; }

    private async Task InitializeAsync()
    {
        try
        {
            Brands = new ObservableCollection<Brand>(await _cars.GetAllBrandsAsync());
            OnPropertyChanged(nameof(Brands));
            await SearchAsync();
        }
        catch (Exception ex)
        {
            AppLog.Error("Ошибка загрузки справочника автомобилей", ex);
            ErrorMessage = "Не удалось загрузить данные: " + (ex.InnerException?.Message ?? ex.Message);
        }
    }

    private async Task SearchAsync()
    {
        IsBusy = true;
        try
        {
            var found = await _cars.SearchAsync(SearchQuery);
            Cars = new ObservableCollection<Car>(found);
            OnPropertyChanged(nameof(Cars));
            OnPropertyChanged(nameof(ResultSummary));

            SelectedCar = null;
            CancelEdit();
        }
        catch (Exception ex)
        {
            AppLog.Error("Ошибка поиска автомобилей", ex);
            ErrorMessage = "Ошибка поиска: " + (ex.InnerException?.Message ?? ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadModelsAsync(int? selectModelId = null)
    {
        if (SelectedBrand is null)
        {
            Models = new ObservableCollection<Model>();
        }
        else
        {
            try
            {
                Models = new ObservableCollection<Model>(await _cars.GetModelsByBrandAsync(SelectedBrand.Id));
            }
            catch (Exception ex)
            {
                AppLog.Error("Ошибка загрузки моделей", ex);
                Models = new ObservableCollection<Model>();
            }
        }

        SelectedModel = selectModelId is null
            ? null
            : Models.FirstOrDefault(m => m.Id == selectModelId.Value);
        OnPropertyChanged(nameof(Models));
    }

    /// <summary>Переводит выбранный автомобиль в режим редактирования.</summary>
    private async Task StartEditAsync()
    {
        var car = SelectedCar;
        if (car is null)
            return;

        ErrorMessage = string.Empty;
        PlateNumber = car.PlateNumber;
        IsEditing = true;

        // Марка и модель подставляются из автомобиля, список владельцев загружается при необходимости.
        _selectedBrand = car.Model?.Brand;
        OnPropertyChanged(nameof(SelectedBrand));
        await LoadModelsAsync(car.ModelId);

        if (Owners.Count == 0)
        {
            try
            {
                Owners = new ObservableCollection<Client>(await _clients.SearchAsync(null));
                OnPropertyChanged(nameof(Owners));
            }
            catch (Exception ex)
            {
                AppLog.Error("Ошибка загрузки списка владельцев", ex);
                Owners = new ObservableCollection<Client>();
            }
        }

        SelectedOwner = car.Client ?? Owners.FirstOrDefault(o => o.Id == car.ClientId);
    }

    private async Task SaveAsync()
    {
        var car = SelectedCar;
        if (car is null)
            return;

        var plateError = Validators.ValidatePlateNumber(PlateNumber);
        if (plateError is not null)
        {
            ErrorMessage = plateError;
            return;
        }

        if (SelectedModel is null)
        {
            ErrorMessage = "Выберите марку и модель автомобиля.";
            return;
        }

        if (SelectedOwner is null)
        {
            ErrorMessage = "Выберите владельца автомобиля.";
            return;
        }

        IsBusy = true;
        try
        {
            var plate = PlateNumber.Trim().ToUpperInvariant();

            // Сервис получает копию: при отказе список остаётся в прежнем виде.
            await _cars.UpdateAsync(new Car
            {
                Id = car.Id,
                ClientId = SelectedOwner.Id,
                ModelId = SelectedModel.Id,
                PlateNumber = plate
            });

            car.PlateNumber = plate;
            car.ModelId = SelectedModel.Id;
            car.Model = SelectedModel;
            car.ClientId = SelectedOwner.Id;
            car.Client = SelectedOwner;

            IsEditing = false;
            ErrorMessage = string.Empty;
            OnPropertyChanged(nameof(Cars));
            AppLog.Info($"Обновлён автомобиль (ID {car.Id}).");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void CancelEdit()
    {
        IsEditing = false;
        _selectedBrand = null;
        OnPropertyChanged(nameof(SelectedBrand));
        Models = new ObservableCollection<Model>();
        OnPropertyChanged(nameof(Models));
        SelectedModel = null;
        SelectedOwner = null;
        PlateNumber = string.Empty;
        ErrorMessage = string.Empty;
        CommandManager.InvalidateRequerySuggested();
    }

    private async Task DeleteAsync()
    {
        var car = SelectedCar;
        if (car is null)
            return;

        var owner = car.Client?.FullName ?? "не указан";
        var answer = System.Windows.MessageBox.Show(
            $"Удалить автомобиль «{car.PlateNumber}» (владелец: {owner})?",
            "Подтверждение удаления",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (answer != System.Windows.MessageBoxResult.Yes)
            return;

        IsBusy = true;
        try
        {
            await _cars.DeleteAsync(car.Id);
            Cars.Remove(car);
            OnPropertyChanged(nameof(Cars));
            OnPropertyChanged(nameof(ResultSummary));
            SelectedCar = null;
            ErrorMessage = string.Empty;
            AppLog.Info($"Удалён автомобиль (ID {car.Id}).");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
