using BikeRentalClient.ViewModels;

namespace BikeRentalClient.Views;

public partial class AdminPage : ContentPage
{
    public AdminPage(AdminViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is AdminViewModel vm)
        {
            await vm.LoadDataCommand.ExecuteAsync(null);
        }
    }
}