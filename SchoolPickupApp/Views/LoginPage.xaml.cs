using System;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }
        
        protected override void OnAppearing()
        {
            base.OnAppearing();
            
            // Check if user is already logged in
            if (DataService.IsLoggedIn())
            {
                var user = DataService.GetCurrentUser();
                if (user != null)
                {
                    // User is already logged in, go to dashboard
                    Application.Current.MainPage = new AppShell();
                }
            }
        }
        
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string email = EmailEntry?.Text?.Trim() ?? "";
            string password = PasswordEntry?.Text ?? "";
            
            if (string.IsNullOrWhiteSpace(email))
            {
                await DisplayAlert("Error", "Please enter your email", "OK");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Please enter your password", "OK");
                return;
            }
            
            // For demo, accept any non-empty password
            var user = new User
            {
                Email = email,
                FullName = email.Split('@')[0],
                IsLoggedIn = true
            };
            
            DataService.SaveUser(user);
            
            // Navigate to main app
            Application.Current.MainPage = new AppShell();
        }
        
        private async void OnRegisterTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }
    }
}
