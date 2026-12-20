using System;
using System.IO;
using System.Xml.Serialization;

namespace DeskSwitch
{
    [Serializable]
    public class AppSettings
    {
        public const int MinThresholdPx = 20;
        public const int MaxThresholdPx = 300;
        public const int DefaultThresholdPx = 80;

        public bool Enabled { get; set; }
        public int DragThresholdPx { get; set; }
        public bool NaturalDirection { get; set; }
        public bool EnableVerticalGestures { get; set; }

        public AppSettings()
        {
            Enabled = true;
            DragThresholdPx = DefaultThresholdPx;
            NaturalDirection = true;
            EnableVerticalGestures = true;
        }

        public AppSettings Clone()
        {
            AppSettings copy = new AppSettings();
            copy.Enabled = this.Enabled;
            copy.DragThresholdPx = this.DragThresholdPx;
            copy.NaturalDirection = this.NaturalDirection;
            copy.EnableVerticalGestures = this.EnableVerticalGestures;
            return copy;
        }

        public void Clamp()
        {
            if (DragThresholdPx < MinThresholdPx)
                DragThresholdPx = MinThresholdPx;
            if (DragThresholdPx > MaxThresholdPx)
                DragThresholdPx = MaxThresholdPx;
        }

        public static string GetSettingsDirectory()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "DeskSwitch");
        }

        public static string GetSettingsFilePath()
        {
            return Path.Combine(GetSettingsDirectory(), "settings.xml");
        }

        public static AppSettings Load()
        {
            string path = GetSettingsFilePath();
            try
            {
                if (!File.Exists(path))
                    return new AppSettings();

                XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));
                using (FileStream fs = File.OpenRead(path))
                {
                    AppSettings loaded = serializer.Deserialize(fs) as AppSettings;
                    if (loaded == null)
                        return new AppSettings();
                    loaded.Clamp();
                    return loaded;
                }
            }
            catch
            {
                return new AppSettings();
            }
        }

        public void Save()
        {
            Clamp();
            string dir = GetSettingsDirectory();
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            string path = GetSettingsFilePath();
            string tempPath = path + ".tmp";

            XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));
            using (FileStream fs = File.Create(tempPath))
            {
                serializer.Serialize(fs, this);
            }

            if (File.Exists(path))
                File.Replace(tempPath, path, null);
            else
                File.Move(tempPath, path);
        }
    }
}
