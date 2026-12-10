using System.Collections.Generic;
using Newtonsoft.Json;

namespace AtelierCSharp.Models
{
    public class Room
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("capacity")]
        public int Capacity { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("current_event")]
        public RoomEvent CurrentEvent { get; set; }

        [JsonProperty("next_event")]
        public RoomEvent NextEvent { get; set; }

        [JsonProperty("schedule_today")]
        public List<RoomEvent> ScheduleToday { get; set; } = new List<RoomEvent>();

        public bool IsOccupied => Status == "occupied";
    }
}