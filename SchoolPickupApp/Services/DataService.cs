using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using SchoolPickupApp.Models;

namespace SchoolPickupApp.Services
{
    public static class DataService
    {
        public static void SaveUser(User user)
        {
            Preferences.Set("CurrentUser", JsonConvert.SerializeObject(user));
            Preferences.Set("IsLoggedIn", true);
        }
        
        public static User GetCurrentUser()
        {
            var userJson = Preferences.Get("CurrentUser", "");
            if (string.IsNullOrEmpty(userJson))
                return null;
            return JsonConvert.DeserializeObject<User>(userJson);
        }
        
        public static void Logout()
        {
            Preferences.Set("IsLoggedIn", false);
            Preferences.Set("CurrentUser", "");
        }
        
        public static bool IsLoggedIn()
        {
            return Preferences.Get("IsLoggedIn", false);
        }
        
        public static List<Child> GetChildren()
        {
            var user = GetCurrentUser();
            if (user == null) return new List<Child>();
            
            var childrenJson = Preferences.Get($"Children_{user.Email}", "[]");
            var children = JsonConvert.DeserializeObject<List<Child>>(childrenJson);
            return children ?? new List<Child>();
        }
        
        public static void SaveChild(Child child)
        {
            var user = GetCurrentUser();
            if (user == null) return;
            
            var children = GetChildren();
            var existing = children.FirstOrDefault(c => c.Id == child.Id);
            if (existing != null)
            {
                children.Remove(existing);
            }
            children.Add(child);
            Preferences.Set($"Children_{user.Email}", JsonConvert.SerializeObject(children));
        }
        
        public static void DeleteChild(string childId)
        {
            var user = GetCurrentUser();
            if (user == null) return;
            
            var children = GetChildren();
            children.RemoveAll(c => c.Id == childId);
            Preferences.Set($"Children_{user.Email}", JsonConvert.SerializeObject(children));
        }
        
        public static List<Trip> GetTrips()
        {
            var user = GetCurrentUser();
            if (user == null) return new List<Trip>();
            
            var tripsJson = Preferences.Get($"Trips_{user.Email}", "[]");
            var trips = JsonConvert.DeserializeObject<List<Trip>>(tripsJson);
            return trips ?? new List<Trip>();
        }
        
        public static void SaveTrip(Trip trip)
        {
            var user = GetCurrentUser();
            if (user == null) return;
            
            trip.ParentEmail = user.Email;
            var trips = GetTrips();
            trips.Add(trip);
            Preferences.Set($"Trips_{user.Email}", JsonConvert.SerializeObject(trips));
        }
        
        public static void UpdateTripStatus(string tripId, string status)
        {
            var user = GetCurrentUser();
            if (user == null) return;
            
            var trips = GetTrips();
            var trip = trips.FirstOrDefault(t => t.Id == tripId);
            if (trip != null)
            {
                trip.Status = status;
                Preferences.Set($"Trips_{user.Email}", JsonConvert.SerializeObject(trips));
            }
        }
        
        public static List<Trip> GetUpcomingTrips()
        {
            return GetTrips().Where(t => t.Status != "Completed" && t.Status != "Cancelled").OrderBy(t => t.PickupTime).ToList();
        }
        
        public static List<Trip> GetTripHistory()
        {
            return GetTrips().Where(t => t.Status == "Completed" || t.Status == "Cancelled").OrderByDescending(t => t.PickupTime).ToList();
        }
    }
}
