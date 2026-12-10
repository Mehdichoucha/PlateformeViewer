using System.IO;
using AtelierCSharp.Models;
using Newtonsoft.Json;

namespace AtelierCSharp.Services
{
    public static class MockLoader
    {
        /// Convertit un texte JSON en objets C#.
        public static RoomResponse Parse(string json)
        {
            return JsonConvert.DeserializeObject<RoomResponse>(json);
        }

        public static RoomResponse LoadFromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Mock introuvable", path);

            return Parse(File.ReadAllText(path));
        }
    }
}