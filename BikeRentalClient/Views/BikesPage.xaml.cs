namespace BikeRentalClient.Views;

public partial class BikesPage : ContentPage
{
    public BikesPage(ViewModels.BikesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.BikesViewModel vm)
        {
            //вызываем загрузку данных принудительно
            if (vm.LoadBikesCommand.CanExecute(null))
            {
                vm.LoadBikesCommand.Execute(null);
            }
        }
    }
}