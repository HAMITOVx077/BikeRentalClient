using BikeRentalClient.ViewModels;
using Microsoft.Maui.Controls;

namespace BikeRentalClient.Views
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage(ProfileViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            //загружаем профиль при открытии страницы
            if (BindingContext is ProfileViewModel viewModel)
            {
                viewModel.LoadProfileCommand.ExecuteAsync(null);
            }
        }
    }
}