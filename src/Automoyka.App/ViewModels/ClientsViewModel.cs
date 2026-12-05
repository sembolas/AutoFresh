using System.Collections.ObjectModel;
using System.Windows.Input;
using Automoyka.App.Infrastructure;
using Automoyka.Core.Enums;
using Automoyka.Core.Interfaces;
using Automoyka.Core.Models;
using Automoyka.Core.Validation;

namespace Automoyka.App.ViewModels;

/// <summary>
/// Раздел «Клиенты»: поиск, карточка клиента с валидацией, автомобили
/// и история записей (ТЗ 4.3, этап 5 плана работ).
/// </summary>
public class ClientsViewModel : ViewModelBase
{
    private readonly IClientService _clients;
    private readonly ICarService _cars;
    private readonly IPermissionService _permissions;

    private string _searchQuery = string.Empty;
    private Client? _selectedClient;
    private bool _isEditing;
    private bool _isBusy;
    private string _errorMessage = string.Empty;

    // Поля карточки при создании/редактировании.
    private string _lastName = string.Empty;
    private string _firstName = string.Empty;
    private string _middleName = string.Empty;
    private string _phone = string.Empty;

    // Поля формы автомобиля.
    private string _plateNumber = string.Empty;
    private Brand? _selectedBrand;
    private Model? _selectedModel;
    private Car? _selectedCar;
    private bool _isCarEditing;

    public ClientsViewModel(IClientService clients, ICarService cars, IPermissionService permissions)
    {
        _clients = clients;
        _cars = cars;
        _permissions = permissions;

        SearchCommand = new RelayCommand(async _ => await SearchAsync(), _ => !IsBusy);
        NewClientCommand = new RelayCommand(_ => StartCreate(), _ => CanManage && !IsBusy && !IsEditing);
        EditClientCommand = new RelayCommand(_ => StartEdit(), _ => CanManage && SelectedClient is not null && !IsEditing);
        SaveClientCommand = new RelayCommand(async _ => await SaveClientAsync(), _ => IsEditing && !IsBusy);
        CancelEditCommand = new RelayCommand(_ => CancelEdit(), _ => IsEditing && !IsBusy);
        AddCarCommand = new RelayCommand(async _ => await AddCarAsync(),
            _ => CanManageCars && SelectedClient is not null && !IsBusy && !IsCarEditing);
        EditCarCommand = new RelayCommand(async _ => await StartCarEditAsync(),
            _ => CanManageCars && SelectedCar is not null && !IsBusy && !IsCarEditing);
        SaveCarCommand = new RelayCommand(async _ => await SaveCarAsync(), _ => IsCarEditing && !IsBusy);
        CancelCarEditCommand = new RelayCommand(_ => CancelCarEdit(), _ => IsCarEditing && !IsBusy);
        DeleteCarCommand = new RelayCommand(async _ => await DeleteCarAsync(),
            _ => CanManageCars && SelectedCar is not null && !IsBusy && !IsCarEditing);

        _ = InitializeAsync();
    }

    public string Title => "Клиенты";
    public string Description => "Поиск по телефону, фамилии или госномеру; карточка клиента и его автомобили.";

    public bool CanManage => _permissions.Has(AppPermission.ManageClients);

    /// <summary>Добавление, изменение и удаление автомобилей (ТЗ 4.2.2).</summary>
    public bool CanManageCars => _permissions.Has(AppPermission.ManageCars);

    private ObservableCollection<Client> _clientList = new();
    private ObservableCollection<Car> _carList = new();
    private ObservableCollection<Booking> _historyList = new();
    private ObservableCollection<Brand> _brandList = new();
    private ObservableCollection<Model> _modelList = new();

    public ObservableCollection<Client> Clients { get => _clientList; private set => SetProperty(ref _clientList, value); }
    public ObservableCollection<Car> ClientCars { get => _carList; private set => SetProperty(ref _carList, value); }
    public ObservableCollection<Booking> BookingHistory { get => _historyList; private set => SetProperty(ref _historyList, value); }
    public ObservableCollection<Brand> Brands { get => _brandList; private set => SetProperty(ref _brandList, value); }
    public ObservableCollection<Model> Models { get => _modelList; private set => SetProperty(ref _modelList, value); }

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (SetProperty(ref _searchQuery, value))
                _ = SearchAsync();
        }
    }

    public Client? SelectedClient
    {
        get => _selectedClient;
        set
        {
            if (SetProperty(ref _selectedClient, value) && value is not null)
                _ = LoadCardAsync(value.Id);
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

    /// <summary>Карточка просмотре (не в режиме редактирования).</summary>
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

    // --- Поля карточки ---

    public string LastName { get => _lastName; set => SetProperty(ref _lastName, value); }
    public string FirstName { get => _firstName; set => SetProperty(ref _firstName, value); }
    public string MiddleName { get => _middleName; set => SetProperty(ref _middleName, value); }
    public string Phone { get => _phone; set => SetProperty(ref _phone, value); }

    // --- Поля формы автомобиля ---

    public string PlateNumber { get => _plateNumber; set => SetProperty(ref _plateNumber, value); }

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

    /// <summary>Автомобиль, выбранный в списке автомобилей клиента.</summary>
    public Car? SelectedCar
    {
        get => _selectedCar;
        set
        {
            if (SetProperty(ref _selectedCar, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    /// <summary>Форма автомобиля открыта для изменения, а не для добавления.</summary>
    public bool IsCarEditing
    {
        get => _isCarEditing;
        private set
        {
            if (SetProperty(ref _isCarEditing, value))
            {
                OnPropertyChanged(nameof(IsCarViewing));
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public bool IsCarViewing => !IsCarEditing;

    // --- Команды ---

    public ICommand SearchCommand { get; }
    public ICommand NewClientCommand { get; }
    public ICommand EditClientCommand { get; }
    public ICommand SaveClientCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand AddCarCommand { get; }
    public ICommand EditCarCommand { get; }
    public ICommand SaveCarCommand { get; }
    public ICommand CancelCarEditCommand { get; }
    public ICommand DeleteCarCommand { get; }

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
            AppLog.Error("Ошибка загрузки справочников клиентов", ex);
            ErrorMessage = "Не удалось загрузить данные: " + (ex.InnerException?.Message ?? ex.Message);
        }
    }

    private async Task SearchAsync()
    {
        IsBusy = true;
        try
        {
            var found = await _clients.SearchAsync(SearchQuery);
            Clients = new ObservableCollection<Client>(found);
            OnPropertyChanged(nameof(Clients));

            // Карточка предыдущего клиента не должна оставаться на экране.
            SelectedClient = null;
            ClientCars = new ObservableCollection<Car>();
            BookingHistory = new ObservableCollection<Booking>();
            OnPropertyChanged(nameof(ClientCars));
            OnPropertyChanged(nameof(BookingHistory));
        }
        catch (Exception ex)
        {
            AppLog.Error("Ошибка поиска клиентов", ex);
            ErrorMessage = "Ошибка поиска: " + (ex.InnerException?.Message ?? ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadCardAsync(int clientId)
    {
        try
        {
            var full = await _clients.GetByIdAsync(clientId);
            if (full is null)
                return;

            ClientCars = new ObservableCollection<Car>(full.Cars);
            BookingHistory = new ObservableCollection<Booking>(
                full.Bookings.OrderByDescending(b => b.StartTime));
            OnPropertyChanged(nameof(ClientCars));
            OnPropertyChanged(nameof(BookingHistory));

            // Список автомобилей обновлён — выбор и форма сбрасываются.
            CancelCarEdit();
        }
        catch (Exception ex)
        {
            AppLog.Error("Ошибка загрузки карточки клиента", ex);
            ErrorMessage = "Ошибка загрузки карточки: " + (ex.InnerException?.Message ?? ex.Message);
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

    // --- Карточка клиента ---

    private void StartCreate()
    {
        LastName = FirstName = MiddleName = Phone = string.Empty;
        ErrorMessage = string.Empty;
        IsEditing = true;
    }

    private void StartEdit()
    {
        if (SelectedClient is null)
            return;

        LastName = SelectedClient.LastName;
        FirstName = SelectedClient.FirstName;
        MiddleName = SelectedClient.MiddleName ?? string.Empty;
        Phone = SelectedClient.Phone;
        ErrorMessage = string.Empty;
        IsEditing = true;
    }

    private void CancelEdit()
    {
        IsEditing = false;
        ErrorMessage = string.Empty;
    }

    private async Task SaveClientAsync()
    {
        // Проверка на стороне UI (Те же правила, что и в сервисе).
        var error = Validators.ValidateName(LastName) is { } e1 ? e1
                  : Validators.ValidateName(FirstName) is { } e2 ? e2
                  : string.IsNullOrWhiteSpace(MiddleName) ? null
                  : Validators.ValidateName(MiddleName);
        error ??= Validators.ValidatePhone(Phone);

        if (error is not null)
        {
            ErrorMessage = error;
            return;
        }

        IsBusy = true;
        try
        {
            if (SelectedClient is null)
            {
                var created = await _clients.CreateAsync(new Client
                {
                    LastName = LastName.Trim(),
                    FirstName = FirstName.Trim(),
                    MiddleName = string.IsNullOrWhiteSpace(MiddleName) ? null : MiddleName.Trim(),
                    Phone = Phone.Trim()
                });

                Clients.Insert(0, created);
                SelectedClient = created;
                AppLog.Info($"Создан клиент (ID {created.Id}).");
            }
            else
            {
                var updated = SelectedClient;
                updated.LastName = LastName.Trim();
                updated.FirstName = FirstName.Trim();
                updated.MiddleName = string.IsNullOrWhiteSpace(MiddleName) ? null : MiddleName.Trim();
                updated.Phone = Phone.Trim();

                await _clients.UpdateAsync(updated);
                OnPropertyChanged(nameof(Clients));
                await LoadCardAsync(updated.Id);
                AppLog.Info($"Обновлён клиент (ID {updated.Id}).");
            }

            IsEditing = false;
            ErrorMessage = string.Empty;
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

    // --- Автомобили ---

    private async Task AddCarAsync()
    {
        if (SelectedClient is null)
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

        IsBusy = true;
        try
        {
            var car = await _cars.CreateAsync(new Car
            {
                ClientId = SelectedClient.Id,
                ModelId = SelectedModel.Id,
                PlateNumber = PlateNumber.Trim().ToUpperInvariant()
            });

            ClientCars.Add(car);
            OnPropertyChanged(nameof(ClientCars));
            PlateNumber = string.Empty;
            SelectedBrand = null;
            ErrorMessage = string.Empty;
            AppLog.Info($"Добавлен автомобиль (ID {car.Id}) клиента {SelectedClient.Id}.");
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

    /// <summary>Открыть форму автомобиля для редактирования.</summary>
    private async Task StartCarEditAsync()
    {
        var car = SelectedCar;
        if (car is null)
            return;

        ErrorMessage = string.Empty;
        PlateNumber = car.PlateNumber;
        IsCarEditing = true;

        // Подставляем марку и загружаем модели (без сброса выбранной модели).
        var brand = car.Model?.Brand;
        _selectedBrand = brand;
        OnPropertyChanged(nameof(SelectedBrand));
        await LoadModelsAsync(car.ModelId);
    }

    private async Task SaveCarAsync()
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

        IsBusy = true;
        try
        {
            var plate = PlateNumber.Trim().ToUpperInvariant();

            // Сервис получает копию: при отказе список остаётся в прежнем виде.
            await _cars.UpdateAsync(new Car
            {
                Id = car.Id,
                ClientId = car.ClientId,
                ModelId = SelectedModel.Id,
                PlateNumber = plate
            });

            car.PlateNumber = plate;
            car.ModelId = SelectedModel.Id;
            car.Model = SelectedModel;

            IsCarEditing = false;
            ErrorMessage = string.Empty;
            OnPropertyChanged(nameof(ClientCars));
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

    private void CancelCarEdit()
    {
        IsCarEditing = false;
        SelectedBrand = null;
        PlateNumber = string.Empty;
        CommandManager.InvalidateRequerySuggested();
    }

    private async Task DeleteCarAsync()
    {
        var car = SelectedCar;
        if (car is null)
            return;

        var owner = SelectedClient?.FullName ?? "клиента";
        var answer = System.Windows.MessageBox.Show(
            $"Удалить автомобиль «{car.PlateNumber}» владельца {owner}?",
            "Подтверждение удаления",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (answer != System.Windows.MessageBoxResult.Yes)
            return;

        IsBusy = true;
        try
        {
            await _cars.DeleteAsync(car.Id);
            ClientCars.Remove(car);
            OnPropertyChanged(nameof(ClientCars));
            SelectedCar = null;
            ErrorMessage = string.Empty;
            AppLog.Info($"Удалён автомобиль (ID {car.Id}) клиента {SelectedClient?.Id}.");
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
