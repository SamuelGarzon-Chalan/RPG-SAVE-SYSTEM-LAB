using System;
using System.IO;
using System.Text.Json;

namespace RPG_SAVE_SYSTEM_LAB
{
    public static class SaveManager
    {
        private const string SavesFolder = "Saves";

        public static void Save(ISaveable entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            Directory.CreateDirectory(SavesFolder);
            var fileName = GetFileName(entity);
            var path = Path.Combine(SavesFolder, fileName);

            var json = entity.ToJson();
            File.WriteAllText(path, json);
        }

        public static T? Load<T>(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Path cannot be empty.", nameof(path));

            var fullPath = Path.Combine(SavesFolder, path);
            if (!File.Exists(fullPath)) return default;

            var json = File.ReadAllText(fullPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            try
            {
                return JsonSerializer.Deserialize<T>(json, options);
            }
            catch
            {
                return default;
            }
        }

        private static string GetFileName(ISaveable entity)
        {
            // If the object has a Name property, use it; otherwise use type name
            var type = entity.GetType();
            var nameProp = type.GetProperty("Name");
            var name = nameProp?.GetValue(entity)?.ToString();
            var safeName = string.IsNullOrWhiteSpace(name) ? type.Name : name;
            return safeName + ".json";
        }
    }
}
