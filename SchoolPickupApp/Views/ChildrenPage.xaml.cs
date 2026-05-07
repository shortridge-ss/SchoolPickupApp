using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class ChildrenPage : ContentPage
    {
        private ObservableCollection<Child> _children;
        
        public ChildrenPage()
        {
            InitializeComponent();
            _children = new ObservableCollection<Child>();
            ChildrenView.ItemsSource = _children;
            LoadChildren();
        }
        
        private void LoadChildren()
        {
            var children = DataService.GetChildren();
            _children.Clear();
            foreach (var child in children)
            {
                _children.Add(child);
            }
        }
        
        private async void OnAddChildClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddEditChildPage());
        }
        
        private async void OnEditClicked(object sender, EventArgs e)
        {
            if ((sender as Button)?.CommandParameter is Child child)
            {
                await Navigation.PushAsync(new AddEditChildPage(child));
            }
        }
        
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if ((sender as Button)?.CommandParameter is Child child)
            {
                bool confirm = await DisplayAlert("Delete", $"Delete {child.Name}?", "Yes", "No");
                if (confirm)
                {
                    DataService.DeleteChild(child.Id);
                    LoadChildren();
                }
            }
        }
        
        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadChildren();
        }
    }
}
