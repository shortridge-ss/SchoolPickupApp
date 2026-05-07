using SchoolPickupApp.Services;
using SchoolPickupApp.Views;

namespace SchoolPickupApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        
        // Always show login page first - the app will check if user is logged in
        // But login page handles the navigation to dashboard if already logged in
        MainPage = new NavigationPage(new LoginPage());
    }
}
