using System;
using System.Threading.Tasks;
using AtelierCSharp.Models;

namespace AtelierCSharp.Services
{
    public class RoomService
    {
        private readonly IRoomDataSource _primary;
        private readonly IRoomDataSource _fallback;

        public RoomResponse Data { get; private set; }
        public DataSource Source { get; private set; } = DataSource.None;
        public DateTime LoadedAt { get; private set; }

        public Action<string> Log { get; set; } = delegate { };

        public RoomService(IRoomDataSource primary, IRoomDataSource fallback)
        {
            _primary = primary;
            _fallback = fallback;
        }

        public async Task<RoomResponse> LoadAsync()
        {
            try
            {
                Store(await _primary.GetRoomAsync(), DataSource.Api);
            }
            catch (Exception e)
            {
                Log("API indisponible (" + e.Message + "), utilisation du mock.");
                Store(await _fallback.GetRoomAsync(), DataSource.Mock);
            }

            return Data;
        }

        private void Store(RoomResponse data, DataSource source)
        {
            Data = data;
            Source = source;
            LoadedAt = DateTime.Now;
        }
    }
}