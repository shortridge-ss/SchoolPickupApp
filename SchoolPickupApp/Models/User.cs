namespace SchoolPickupApp.Models
{
    public class User
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string UserType { get; set; } = "Parent";
        public bool IsLoggedIn { get; set; }
    }
}
