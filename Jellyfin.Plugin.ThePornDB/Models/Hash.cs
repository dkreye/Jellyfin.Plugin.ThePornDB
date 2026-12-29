using Newtonsoft.Json;

namespace ThePornDB.Models
{
    public struct Hash
    {
        [JsonProperty(PropertyName = "hash")]
        public string Value { get; set; }

        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }
    }
}
