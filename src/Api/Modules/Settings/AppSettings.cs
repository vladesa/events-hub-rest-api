namespace Api.Modules.Settings;

public class AppSettings
{
    public const string SectionName = "AppSettings";

    public string ApplicationName { get; set; } = "EventsHub";
    public string[] AllowedOrigins { get; set; } = [];
}