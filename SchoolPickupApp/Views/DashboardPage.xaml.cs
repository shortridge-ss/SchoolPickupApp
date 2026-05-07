using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class DashboardPage : ContentPage
    {
        private ObservableCollection<Trip> _upcomingTrips;
        
        public DashboardPage()
        {
            InitializeComponent();
            _upcomingTrips = new ObservableCollection<Trip>();
            UpcomingTripsView.ItemsSource = _upcomingTrips;
            LoadData();
        }
        
        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadData();
        }
        
        private void LoadData()
        {
            var user = DataService.GetCurrentUser();
            if (user != null)
            {
                UserNameLabel.Text = user.FullName;
            }
            
            var trips = DataService.GetUpcomingTrips();
            _upcomingTrips.Clear();
            foreach (var trip in trips)
            {
                _upcomingTrips.Add(trip);
            }
            
            var allTrips = DataService.GetTrips();
            TotalRidesLabel.Text = allTrips.Count.ToString();
            PendingRidesLabel.Text = allTrips.Count(t => t.Status == "Pending").ToString();
            
            var children = DataService.GetChildren();
            ChildrenCountLabel.Text = children.Count.ToString();
        }
        
        private async void OnTripSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Trip trip)
            {
                string action = await DisplayActionSheet("Trip Options", "Cancel", null,
                    "Track Ride", "Cancel Trip");
                
                switch (action)
                {
                    case "Track Ride":
                        await Navigation.PushAsync(new TrackRidePage());
                        break;
                    case "Cancel Trip":
                        bool confirm = await DisplayAlert("Cancel Trip", 
                            "Are you sure you want to cancel this trip?", "Yes", "No");
                        if (confirm)
                        {
                            DataService.UpdateTripStatus(trip.Id, "Cancelled");
                            LoadData();
                            await DisplayAlert("Success", "Trip cancelled", "OK");
                        }
                        break;
                }
                ((CollectionView)sender).SelectedItem = null;
            }
        }
        
        private async void OnBookRideClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BookRidePage());
        }
        
        private async void OnChildrenClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ChildrenPage());
        }
        
        private async void OnHistoryClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RideHistoryPage());
        }
        
        private bool _isRefreshing;
        public bool IsRefreshing
        {
            get => _isRefreshing;
            set { _isRefreshing = value; OnPropertyChanged(); }
        }
        
        public Command RefreshCommand => new Command(() =>
        {
            IsRefreshing = true;
            LoadData();
            IsRefreshing = false;
        });
    }
}
