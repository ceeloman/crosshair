using System;
using System.Drawing;
using System.IO;
using System.Text.Json;

namespace CrosshairOverlay
{
    public class CrosshairConfig
    {
        public int TopBarWidth { get; set; } = 10;
        public int VerticalLineHeight { get; set; } = 8;
        public int Thickness { get; set; } = 2;
        public int CenterGap { get; set; } = 0;
        public int ColorR { get; set; } = 0;
        public int ColorG { get; set; } = 255;
        public int ColorB { get; set; } = 0;
        public int Opacity { get; set; } = 255;
        public bool OutlineEnabled { get; set; } = true;
        public int OutlineThickness { get; set; } = 1;
        public string ToggleHotkey { get; set; } = "F10";
        public bool AutoStart { get; set; } = false;

        private static readonly string ConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "CrosshairOverlay",
            "config.json"
        );

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigPath, json);
        }

        public static CrosshairConfig Load()
        {
            if (File.Exists(ConfigPath))
            {
                try
                {
                    string json = File.ReadAllText(ConfigPath);
                    return JsonSerializer.Deserialize<CrosshairConfig>(json) ?? new CrosshairConfig();
                }
                catch
                {
                    return new CrosshairConfig();
                }
            }
            return new CrosshairConfig();
        }

        public Color GetColor()
        {
            return Color.FromArgb(Opacity, ColorR, ColorG, ColorB);
        }
    }
}