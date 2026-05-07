using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class RideHistoryPage : ContentPage
    {
        private ObservableCollection<Trip> _trips;
        
        public RideHistoryPage()
        {
            InitializeComponent();
            _trips = new ObservableCollection<Trip>();
            HistoryView.ItemsSource = _trips;
            LoadData();
        }
        
        private void LoadData()
        {
            var history = DataService.GetTripHistory();
            _trips.Clear();
            foreach (var trip in history)
            {
                _trips.Add(trip);
            }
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
