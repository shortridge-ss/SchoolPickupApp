using System;
using System.Linq;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class TrackRidePage : ContentPage
    {
        public TrackRidePage()
        {
            InitializeComponent();
        }
        
        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadActiveRide();
        }
        
        private void LoadActiveRide()
        {
            var activeTrips = DataService.GetUpcomingTrips();
            var activeRide = activeTrips.FirstOrDefault(t => t.Status == "Pending" || t.Status == "Confirmed");
            
            if (activeRide != null)
            {
                // Show active ride details
                NoRideFrame.IsVisible = false;
                ActiveRideFrame.IsVisible = true;
                ActiveStatusLabel.Text = "Ride in Progress";
                
                ChildNameLabel.Text = activeRide.ChildName;
                PickupTimeLabel.Text = activeRide.PickupTime.ToString("MMM dd, yyyy hh:mm tt");
                PickupLocationLabel.Text = activeRide.PickupLocation;
                DropoffLocationLabel.Text = activeRide.DropoffLocation;
                StatusLabel.Text = activeRide.Status;
                FareLabel.Text = $"${activeRide.Fare:F2}";
            }
            else
            {
                // No active ride
                NoRideFrame.IsVisible = true;
                ActiveRideFrame.IsVisible = false;
                ActiveStatusLabel.Text = "No Active Ride";
                
                ChildNameLabel.Text = "-";
                PickupTimeLabel.Text = "-";
                PickupLocationLabel.Text = "-";
                DropoffLocationLabel.Text = "-";
                StatusLabel.Text = "-";
                FareLabel.Text = "-";
            }
        }
        
        private async void OnCallDriverClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Call Driver", "Calling driver at (555) 123-4567", "Call", "Cancel");
        }
        
        private async void OnShareLocationClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Share Location", "Live location shared with family members", "OK");
        }
        
        private async void OnBookRideClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//bookride");
        }
    }
}
