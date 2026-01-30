using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;

namespace Champion_Roleplaying_Project
{
    public class JsonFileCharacterRepository : ICharacterRepository
    {
        private readonly string _fileName;
        private readonly JsonSerializerOptions _options;

        public JsonFileCharacterRepository(string fileName = "characters.json")
        {
            _fileName = fileName;
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };
        }

        public void Save(List<Character> characters, string filePath)
        {
            string fullPath = Path.Combine(filePath, _fileName);
            string jsonString = JsonSerializer.Serialize(characters, _options);
            using (StreamWriter writer = new StreamWriter(_fileName))
            {
                writer.Write(jsonString);
            }
            Console.WriteLine($"Characters saved to {fullPath}");
        }
        public List<Character> Load(string filePath)
        {
            string fullPath = Path.Combine(filePath, _fileName);
            if (!File.Exists(fullPath))
            {
                return new List<Character>();
            }
            string jsonString = File.ReadAllText(fullPath);
            using (StreamReader reader = new StreamReader(_fileName))
            {
                jsonString = reader.ReadToEnd();
            }
            Console.WriteLine($"Characters loaded from {fullPath}");
            return JsonSerializer.Deserialize<List<Character>>(jsonString, _options) ?? new List<Character>();
        }

        public string GetStorageDescription()
        {
            return $"JSON File Storage at '{_fileName}'";
        }
    }
}
