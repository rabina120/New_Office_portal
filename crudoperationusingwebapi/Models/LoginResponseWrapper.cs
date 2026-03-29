namespace crudoperationusingwebapi.Models
{
    public class LoginResponseWrapper
    {
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public LoginResponseDTO Data { get; set; }
        public List<string> Errors { get; set; }
    }
}
