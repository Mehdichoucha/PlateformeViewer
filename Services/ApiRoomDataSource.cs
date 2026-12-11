using System;
using System.Net.Http;
using System.Threading.Tasks;
using AtelierCSharp.Models;

namespace AtelierCSharp.Services
{
    public class ApiRoomDataSource : IRoomDataSource
    {
        private static readonly HttpClient Client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(5)
        };

        private readonly string _url;

        public ApiRoomDataSource(string url)
        {
            _url = url;
        }

        public async Task<RoomResponse> GetRoomAsync()
        {
            if (string.IsNullOrWhiteSpace(_url))
                throw new InvalidOperationException("URL de l'API non configurée.");

            string json = await Client.GetStringAsync(_url);
            RoomResponse data = MockLoader.Parse(json);

            if (data == null || data.Room == null)
                throw new InvalidOperationException("Réponse de l'API vide ou invalide.");

            return data;
        }
    }
}