using System.Collections.Concurrent;

namespace Notification.Alert.Stream.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    //public static class SessionStore
    //{
    //    public static DateTime SessionExpiry;
    //}
    public static class Store
    {
        public static Dictionary<string, int> Tokens = new();
        public static Dictionary<int, List<HttpResponse>> Connections = new();
    }

}
