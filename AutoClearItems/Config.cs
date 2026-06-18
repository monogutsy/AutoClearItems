using System.IO;
using Newtonsoft.Json;
using TShockAPI;

namespace AutoClearItems;

public class Config
{
    [JsonProperty("CleanupIntervalMinutes")]
    public int CleanupIntervalMinutes { get; set; } = 5;

    [JsonProperty("MinimumItemAgeSeconds")]
    public int MinimumItemAgeSeconds { get; set; } = 180;

    [JsonProperty("EnableOneMinuteWarning")]
    public bool EnableOneMinuteWarning { get; set; } = true;

    [JsonProperty("EnableThirtySecondWarning")]
    public bool EnableThirtySecondWarning { get; set; } = true;

    [JsonProperty("EnableTenSecondWarning")]
    public bool EnableTenSecondWarning { get; set; } = true;

    [JsonProperty("EnableFinalCountdown")]
    public bool EnableFinalCountdown { get; set; } = true;

    [JsonProperty("BroadcastMessages")]
    public bool BroadcastMessages { get; set; } = true;

    [JsonProperty("ShowRemovedItemCount")]
    public bool ShowRemovedItemCount { get; set; } = true;

    [JsonProperty("LogCleanupOperations")]
    public bool LogCleanupOperations { get; set; } = true;

    private static readonly string ConfigDirectory = TShock.SavePath;
    private static readonly string ConfigPath = Path.Combine(ConfigDirectory, "AutoClearItems.json");

    public static Config Load()
    {
        try
        {
            if (!Directory.Exists(ConfigDirectory))
            {
                Directory.CreateDirectory(ConfigDirectory);
            }

            if (!File.Exists(ConfigPath))
            {
                var defaultConfig = new Config();
                defaultConfig.Save();
                return defaultConfig;
            }

            string json = File.ReadAllText(ConfigPath);
            var config = JsonConvert.DeserializeObject<Config>(json);

            if (config == null)
            {
                var defaultConfig = new Config();
                defaultConfig.Save();
                return defaultConfig;
            }

            config.Save();
            return config;
        }
        catch
        {
            var defaultConfig = new Config();
            defaultConfig.Save();
            return defaultConfig;
        }
    }

    public void Save()
    {
        try
        {
            if (!Directory.Exists(ConfigDirectory))
            {
                Directory.CreateDirectory(ConfigDirectory);
            }

            string json = JsonConvert.SerializeObject(this, Formatting.Indented);
            File.WriteAllText(ConfigPath, json);
        }
        catch
        {
        }
    }
}
