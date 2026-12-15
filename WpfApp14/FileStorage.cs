using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace WpfApp14
{
    public class FileStorage
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        private readonly string _filePath;

        public FileStorage(string filePath)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        }

        public string FilePath => _filePath;

        public bool Exists() => File.Exists(_filePath);

        public List<Book> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Book>();

            try
            {
                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Book>();

                return JsonSerializer.Deserialize<List<Book>>(json, JsonOptions)
                       ?? new List<Book>();
            }
            catch
            {
                return new List<Book>();
            }
        }

        public void Save(IEnumerable<Book> books)
        {
            string json = JsonSerializer.Serialize(books, JsonOptions);

            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(_filePath, json);
        }
    }
}