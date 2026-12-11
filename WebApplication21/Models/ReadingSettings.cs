namespace WebApplication21.Models
{
    public static class ReadingSettings
    {
        public const string CookieName = "ReadingTheme";
        public const string Light = "light";
        public const string Dark = "dark";

        public static string Normalize(string? theme) =>
            theme == Dark ? Dark : Light;
    }
}
