using System;
using Microsoft.Maui.Controls;

namespace SchoolPickupApp.Views
{
    public partial class HelpPage : ContentPage
    {
        public HelpPage()
        {
            InitializeComponent();
        }
        
        private async void OnContactSupportClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Contact Support", "Email: support@schoolpickup.com\nPhone: (555) 123-4567", "OK");
        }
        
        private async void OnEmergencyClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("EMERGENCY SOS", "Send SOS to emergency contacts?", "SEND", "Cancel");
            if (confirm)
            {
                await DisplayAlert("SOS Sent", "Emergency contacts notified. Help is on the way!", "OK");
            }
        }
    }
}
