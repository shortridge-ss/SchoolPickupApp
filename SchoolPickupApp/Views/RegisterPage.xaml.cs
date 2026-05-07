using System;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
        }
        
        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            string fullName = FullNameEntry?.Text?.Trim() ?? "";
            string email = EmailEntry?.Text?.Trim() ?? "";
            string phone = PhoneEntry?.Text?.Trim() ?? "";
            string password = PasswordEntry?.Text ?? "";
            string confirmPassword = ConfirmPasswordEntry?.Text ?? "";
            
            if (string.IsNullOrWhiteSpace(fullName))
            {
                await DisplayAlert("Error", "Please enter your full name", "OK");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                await DisplayAlert("Error", "Please enter a valid email", "OK");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Please enter a password", "OK");
                return;
            }
            
            if (password != confirmPassword)
            {
                await DisplayAlert("Error", "Passwords do not match", "OK");
                return;
            }
            
            var user = new User
            {
                Email = email,
                FullName = fullName,
                Phone = phone,
                IsLoggedIn = true
            };
            
            DataService.SaveUser(user);
            
            await DisplayAlert("Success", "Account created successfully!", "OK");
            
            // Navigate to main app
            Application.Current.MainPage = new AppShell();
        }
        
        private async void OnLoginTapped(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
