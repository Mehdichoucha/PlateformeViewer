using System;
using Newtonsoft.Json;

namespace AtelierCSharp.Models
{
    public class RoomResponse
    {
        [JsonProperty("timestamp")]
        public DateTime Timestamp { get; set; }

        [JsonProperty("room")]
        public Room Room { get; set; }
    }
}