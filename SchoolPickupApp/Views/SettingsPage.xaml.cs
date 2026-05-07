using System;
using Microsoft.Maui.Controls;

namespace SchoolPickupApp.Views
{
    public partial class SettingsPage : ContentPage
    {
        public SettingsPage()
        {
            InitializeComponent();
            LoadSettings();
        }
        
        private void LoadSettings()
        {
            PushNotificationsSwitch.IsToggled = Preferences.Get("PushNotifications", true);
            EmailNotificationsSwitch.IsToggled = Preferences.Get("EmailNotifications", true);
        }
        
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            Preferences.Set("PushNotifications", PushNotificationsSwitch.IsToggled);
            Preferences.Set("EmailNotifications", EmailNotificationsSwitch.IsToggled);
            await DisplayAlert("Success", "Settings saved!", "OK");
        }
    }
}
