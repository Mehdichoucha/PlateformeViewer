using System;
using Newtonsoft.Json;

namespace AtelierCSharp.Models
{
    public class RoomEvent
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("start")]
        public DateTime Start { get; set; }

        [JsonProperty("end")]
        public DateTime End { get; set; }

        [JsonProperty("organizer")]
        public string Organizer { get; set; }
    }
}