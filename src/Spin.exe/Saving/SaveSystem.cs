using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace Spin.exe
{
    /// <summary>
    /// Reads and writes SaveData as a JSON. Never crashes the game:
    /// a missing or broken file loads as a fresh game, and a failed save is only logged.
    /// </summary>
    public class SaveSystem
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        /// <summary>Full path of the save file.</summary>
        public string FilePath { get; }

        public SaveSystem(string filePath = null) // has argument so I can pass in a test path
        {
            FilePath = filePath ?? DefaultPath();
        }

        /// <summary>Mac: ~/Library/Application Support/SpinExe/save.json. Windows: %LOCALAPPDATA%\SpinExe\save.json.</summary>
        private static string DefaultPath()
        {
            string folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string path = Path.Combine(folder, "SpinExe", "save.json");
            return path;
        }

        public bool Save(SaveData data)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)); // does nothing if it exists
                string temp = FilePath + ".tmp";
                File.WriteAllText(temp, JsonSerializer.Serialize(data, JsonOptions));
                File.Move(temp, FilePath, overwrite: true); // swap in the finished file all at once
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.WriteLine("Failed to save game: " + e.Message);
                return false;
            }
        }

        public SaveData Load()
        {
            if (!File.Exists(FilePath))
                return new SaveData(); // first launch
            try
            {
                SaveData data = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(FilePath));
                if (data == null)
                    return new SaveData(); // the file said null

                // A save from an older version, or a hand-edited one, might be missing a whole section
                data.Profile ??= new ProfileData();
                data.Run ??= new RunData();
                data.Version = SaveData.CurrentVersion;
                return data;
            }
            catch (Exception e) when (e is JsonException || e is IOException || e is UnauthorizedAccessException)
            {
                Debug.WriteLine($"Save file unreadable ({e.Message}); starting fresh.");
                KeepBrokenFile();
                return new SaveData();
            }
        }

        /// <summary>Moves a broken save aside so the next autosave doesn't destroy it.</summary>
        private void KeepBrokenFile()
        {
            try { File.Move(FilePath, FilePath + ".broken", overwrite: true); }
            catch (IOException) { } // nothing more to do; we're already starting fresh
        }
    }
}
