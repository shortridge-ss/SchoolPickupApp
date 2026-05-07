using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class BookRidePage : ContentPage
    {
        private List<Child> _children = new List<Child>();
        
        public BookRidePage()
        {
            InitializeComponent();
            PickupDatePicker.MinimumDate = DateTime.Today;
            LoadChildren();
            
            PickupLocationEntry.TextChanged += (s, e) => CalculateFare();
            DropoffLocationEntry.TextChanged += (s, e) => CalculateFare();
        }
        
        private void LoadChildren()
        {
            _children = DataService.GetChildren();
            ChildPicker.Items.Clear();
            
            if (_children.Any())
            {
                foreach (var child in _children)
                {
                    ChildPicker.Items.Add($"{child.Name} (Age {child.Age}, {child.Grade})");
                }
                ChildPicker.SelectedIndex = 0;
                ChildPicker.IsEnabled = true;
            }
            else
            {
                ChildPicker.Items.Add("No children - add one first");
                ChildPicker.IsEnabled = false;
            }
        }
        
        private void CalculateFare()
        {
            var random = new Random();
            var baseFare = 5.00m;
            var distanceFactor = random.Next(1, 10);
            var fare = baseFare + (distanceFactor * 0.5m);
            FareLabel.Text = $"${fare:F2}";
        }
        
        private async void OnBookRideClicked(object sender, EventArgs e)
        {
            if (!ChildPicker.IsEnabled || ChildPicker.SelectedIndex == -1 || _children.Count == 0)
            {
                await DisplayAlert("Error", "Please add a child first in 'My Children' section", "OK");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(PickupLocationEntry.Text))
            {
                await DisplayAlert("Error", "Please enter pickup location", "OK");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(DropoffLocationEntry.Text))
            {
                await DisplayAlert("Error", "Please enter dropoff location", "OK");
                return;
            }
            
            var selectedChild = _children[ChildPicker.SelectedIndex];
            var pickupDateTime = PickupDatePicker.Date.Add(PickupTimePicker.Time);
            
            var trip = new Trip
            {
                ChildId = selectedChild.Id,
                ChildName = selectedChild.Name,
                PickupTime = pickupDateTime,
                PickupLocation = PickupLocationEntry.Text,
                DropoffLocation = DropoffLocationEntry.Text,
                Status = "Pending",
                Fare = decimal.Parse(FareLabel.Text.TrimStart('$')),
                Notes = InstructionsEditor.Text ?? string.Empty
            };
            
            DataService.SaveTrip(trip);
            
            await DisplayAlert("Success", 
                $"Ride booked for {selectedChild.Name} on {pickupDateTime:MMM dd, yyyy hh:mm tt}\nFare: {FareLabel.Text}", 
                "OK");
            
            await Navigation.PopAsync();
        }
    }
}
