using System;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class AddEditChildPage : ContentPage
    {
        private Child _editingChild = new Child();
        private bool _isEditMode;
        
        public string ChildName { get; set; } = string.Empty;
        public string ChildAge { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public string PickupAddress { get; set; } = string.Empty;
        public string DropoffAddress { get; set; } = string.Empty;
        public string SpecialInstructions { get; set; } = string.Empty;
        public string PageTitle { get; set; } = "Add Child";
        
        public AddEditChildPage(Child child = null)
        {
            InitializeComponent();
            BindingContext = this;
            
            // Add grade options
            GradePicker.Items.Add("Pre-K");
            GradePicker.Items.Add("Kindergarten");
            GradePicker.Items.Add("1st Grade");
            GradePicker.Items.Add("2nd Grade");
            GradePicker.Items.Add("3rd Grade");
            GradePicker.Items.Add("4th Grade");
            GradePicker.Items.Add("5th Grade");
            GradePicker.Items.Add("6th Grade");
            
            if (child != null)
            {
                _isEditMode = true;
                _editingChild = child;
                PageTitle = "Edit Child";
                DeleteButton.IsVisible = true;
                
                ChildName = child.Name ?? string.Empty;
                ChildAge = child.Age.ToString();
                SchoolName = child.SchoolName ?? string.Empty;
                PickupAddress = child.PickupAddress ?? string.Empty;
                DropoffAddress = child.DropoffAddress ?? string.Empty;
                SpecialInstructions = child.SpecialInstructions ?? string.Empty;
                
                var gradeIndex = GradePicker.Items.IndexOf(child.Grade ?? "");
                if (gradeIndex >= 0) GradePicker.SelectedIndex = gradeIndex;
            }
        }
        
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ChildName))
            {
                await DisplayAlert("Error", "Please enter child's name", "OK");
                return;
            }
            
            if (!int.TryParse(ChildAge, out int age) || age < 1 || age > 18)
            {
                await DisplayAlert("Error", "Please enter valid age (1-18)", "OK");
                return;
            }
            
            if (GradePicker.SelectedIndex == -1)
            {
                await DisplayAlert("Error", "Please select grade", "OK");
                return;
            }
            
            var child = _isEditMode ? _editingChild : new Child();
            child.Name = ChildName;
            child.Age = age;
            child.Grade = GradePicker.SelectedItem?.ToString() ?? "";
            child.SchoolName = SchoolName ?? "";
            child.PickupAddress = PickupAddress ?? "";
            child.DropoffAddress = DropoffAddress ?? "";
            child.SpecialInstructions = SpecialInstructions ?? "";
            child.ParentEmail = DataService.GetCurrentUser()?.Email ?? "";
            
            DataService.SaveChild(child);
            
            await DisplayAlert("Success", $"Child saved", "OK");
            await Navigation.PopAsync();
        }
        
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Delete", $"Delete {ChildName}?", "Yes", "No");
            if (confirm)
            {
                DataService.DeleteChild(_editingChild.Id);
                await Navigation.PopAsync();
            }
        }
    }
}
