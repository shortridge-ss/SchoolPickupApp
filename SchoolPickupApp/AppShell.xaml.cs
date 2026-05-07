using SchoolPickupApp.Services;
using SchoolPickupApp.Views;

namespace SchoolPickupApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            var user = DataService.GetCurrentUser();
            if (user != null)
            {
                UserEmailLabel.Text = user.Email;
            }
            
            Routing.RegisterRoute("login", typeof(LoginPage));
            Routing.RegisterRoute("register", typeof(RegisterPage));
            Routing.RegisterRoute("dashboard", typeof(DashboardPage));
            Routing.RegisterRoute("bookride", typeof(BookRidePage));
            Routing.RegisterRoute("children", typeof(ChildrenPage));
            Routing.RegisterRoute("history", typeof(RideHistoryPage));
            Routing.RegisterRoute("track", typeof(TrackRidePage));
            Routing.RegisterRoute("settings", typeof(SettingsPage));
            Routing.RegisterRoute("profile", typeof(ProfilePage));
            Routing.RegisterRoute("help", typeof(HelpPage));
            Routing.RegisterRoute("logout", typeof(LogoutPage));
        }
    }
}
