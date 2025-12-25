using BikeRentalClient.ViewModels;
using Microsoft.Maui.Controls;

namespace BikeRentalClient.Views
{
    public partial class RentalsPage : ContentPage
    {
        public RentalsPage(RentalsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            //загружаем аренды при открытии страницы
            if (BindingContext is RentalsViewModel viewModel)
            {
                viewModel.LoadMyRentalsCommand.ExecuteAsync(null);
            }
        }
    }
}