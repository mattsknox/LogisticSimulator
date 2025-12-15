

using Newtonsoft.Json;

namespace ModelLibrary
{
    public class Worker
    {
        [JsonProperty("WorkerId")]
        public int WorkerId { get; set; }
        [JsonProperty("Name")]
        public string Name { get; set; }
        [JsonProperty("Value")]
        public int Value { get; set; }
    }
}
