namespace TypingImprovementProgram.Models
{
    // This class represents an individual user account in the system.
    // It stores individual user details, such as their username, password hash and the Boolean variable which represents whether the Baseline Test has been fully completed by the user.
    // The class is primarily used to retrieve user details from the database for validating login and getting user details.
    // This removes the need for each class to manage each individual property of a user.
    // This class can also be used for any other user-based properties that may be added in the future.
    internal class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public bool BaselineCompleted {  get; set; }
    }
}
