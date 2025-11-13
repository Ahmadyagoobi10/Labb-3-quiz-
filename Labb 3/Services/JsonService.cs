using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using QuizApp.Models;

namespace QuizApp.Services
{
    public class JsonService
    {
        private readonly string folderPath;
        private readonly string filePath;
        private readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public JsonService()
        {
            folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QuizApp");
            filePath = Path.Combine(folderPath, "packs.json");
        }

        public async Task<List<QuestionPack>> LoadAllAsync()
        {
            try
            {
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                if (!File.Exists(filePath))
                {
                    
                    return new List<QuestionPack>();
                }

                using var fs = File.OpenRead(filePath);
                var list = await JsonSerializer.DeserializeAsync<List<QuestionPack>>(fs, options).ConfigureAwait(false);
                return list ?? new List<QuestionPack>();
            }
            catch
            {
            
                return new List<QuestionPack>();
            }
        }

        public async Task SaveAllAsync(IEnumerable<QuestionPack> packs)
        {
            try
            {
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                using var fs = File.Open(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                await JsonSerializer.SerializeAsync(fs, packs, options).ConfigureAwait(false);
            }
            catch
            {
                
                throw;
            }
        }
    }
}
