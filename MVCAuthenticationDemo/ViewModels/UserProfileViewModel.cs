namespace MVCAuthenticationDemo.ViewModels
{
    public class UserProfileViewModel
    {
        //Create a new ViewModel instead of sending the User entity directly to the view.
        public string Name { get; set; }

        public string Email { get; set; }

        public string Role { get; set; }

        public string? ProfileImage { get; set; }
    }
}
