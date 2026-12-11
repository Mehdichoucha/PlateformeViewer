using System.Threading.Tasks;
using AtelierCSharp.Models;

namespace AtelierCSharp.Services
{
    public interface IRoomDataSource
    {
        Task<RoomResponse> GetRoomAsync();
    }
}