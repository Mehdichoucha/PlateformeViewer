using System.Threading.Tasks;
using AtelierCSharp.Models;

namespace AtelierCSharp.Services
{
    public class MockRoomDataSource : IRoomDataSource
    {
        private readonly string _path;

        public MockRoomDataSource(string path)
        {
            _path = path;
        }

        public Task<RoomResponse> GetRoomAsync()
        {
            return Task.FromResult(MockLoader.LoadFromFile(_path));
        }
    }
}