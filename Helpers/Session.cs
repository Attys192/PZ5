namespace PZ5.Helpers
{
    public static class Session
    {
        public static int? UserId { get; private set; }
        public static string Username { get; private set; }

        public static bool IsAuthorized => UserId != null;

        public static void Login(int userId, string username)
        {
            UserId = userId;
            Username = username;

            Properties.Settings.Default.SavedUserId = userId;
            Properties.Settings.Default.SavedUsername = username;
            Properties.Settings.Default.Save();
        }

        public static void Load()
        {
            if (Properties.Settings.Default.SavedUserId > 0)
            {
                UserId = Properties.Settings.Default.SavedUserId;
                Username = Properties.Settings.Default.SavedUsername;
            }
        }

        public static void Logout()
        {
            UserId = null;
            Username = null;

            Properties.Settings.Default.SavedUserId = 0;
            Properties.Settings.Default.SavedUsername = "";
            Properties.Settings.Default.Save();
        }
    }
}
