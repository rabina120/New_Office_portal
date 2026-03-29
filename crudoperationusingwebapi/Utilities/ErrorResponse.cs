using Newtonsoft.Json;

namespace crudoperationusingwebapi.Utilities
{
    public class ErrorResponse
    {
        [JsonProperty("statusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("data")]
        public object Data { get; set; }

        [JsonProperty("errors")]
        public List<string> Errors { get; set; }
    }
}
