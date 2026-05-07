using System;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class LogoutPage : ContentPage
    {
        public LogoutPage()
        {
            InitializeComponent();
            Logout();
        }
        
        private async void Logout()
        {
            bool confirm = await DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");
            if (confirm)
            {
                DataService.Logout();
                Application.Current.MainPage = new NavigationPage(new LoginPage());
            }
            else
            {
                await Shell.Current.GoToAsync("//dashboard");
            }
        }
    }
}
