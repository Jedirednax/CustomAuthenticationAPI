namespace CustomAuthenticationAPI.UsersClasses
{
    public abstract class Users
    {
        public int Id { get; set; } = default;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public Users() { }
        public Users(int Id, string FirstName, string LastName, string Username, string Password)
        {
            this.Id = Id;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Username = Username;
            this.Password = Password;
        }

        /// <summary>
        /// Gets the Username and password from a user object and returns them
        /// </summary>
        /// <returns> A credential object for the current user </returns>
        public UserCredential GetUserCredential()
        {
            return new UserCredential(Username, Password);
        }
    }
}
