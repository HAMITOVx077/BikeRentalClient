namespace BikeRentalClient;

public partial class AppShell : Shell
{
    private bool _isAdmin;
    public bool IsAdmin
    {
        get => _isAdmin;
        set
        {
            _isAdmin = value;
            OnPropertyChanged();
        }
    }

    public AppShell()
    {
        InitializeComponent();
        BindingContext = this;
    }

    //метод, который мы вызовем при логине
    public async Task UpdateAdminStatus()
    {
        var role = await SecureStorage.Default.GetAsync("user_role");
        IsAdmin = (role == "admin");
    }

    protected override async void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);
        await UpdateAdminStatus();
    }
}