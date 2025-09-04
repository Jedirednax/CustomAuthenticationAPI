using System.Text.Json.Serialization;

namespace CustomAuthenticationAPI.UsersClasses
{
    /// <summary>
    /// Stores a usrname and password associated with a user
    /// </summary>
    public class UserCredential
    {
        private string password = string.Empty;
        private string username = string.Empty;

        [JsonPropertyName("username")]
        public string Username { get => username; set => username = value; }
        [JsonPropertyName("password")]
        public string Password { get => password; set => password = value; }

        public UserCredential(string username, string password)
        {
            Username = username;
            Password = password;
        }
        public override string ToString()
        {
            return $"Credentials:\n" +
                   $"\tUsername: {Username}\n" +
                   $"\tPassword: {Password}\n";
        }
    }
}
