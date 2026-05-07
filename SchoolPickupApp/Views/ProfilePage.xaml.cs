using System;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadProfile();
        }
        
        private void LoadProfile()
        {
            var user = DataService.GetCurrentUser();
            if (user != null)
            {
                NameEntry.Text = user.FullName;
                EmailEntry.Text = user.Email;
                PhoneEntry.Text = user.Phone;
            }
        }
        
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            var user = DataService.GetCurrentUser();
            if (user != null)
            {
                user.FullName = NameEntry.Text;
                user.Phone = PhoneEntry.Text;
                DataService.SaveUser(user);
                await DisplayAlert("Success", "Profile updated!", "OK");
            }
        }
    }
}
