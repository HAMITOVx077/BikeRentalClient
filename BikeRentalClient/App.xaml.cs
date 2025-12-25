using BikeRentalClient.Services;

namespace BikeRentalClient
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            //устанавливаем Shell. По умолчанию он покажет первый ShellContent (LoginPage)
            MainPage = new AppShell();
        }

        protected override async void OnStart()
        {
            base.OnStart();
            await CheckAuth();
        }

        private async Task CheckAuth()
        {
            try
            {
                var authService = MauiProgram.Services?.GetService<IAuthService>();
                if (authService == null) return;

                bool isAuth = await authService.IsAuthenticatedAsync();

                if (isAuth)
                {
                    //если авторизован, мгновенно переключаем на вкладки.
                    //используем "//", чтобы сбросить стек навигации.
                    await Shell.Current.GoToAsync("//BikesPage");
                }
                //если не авторизован, ничего не делаем, так как LoginPage и так первая в Shell.
            }
            catch (Exception ex)
            {
                //в случае ошибки на всякий случай сбрасываем на логин
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }
}