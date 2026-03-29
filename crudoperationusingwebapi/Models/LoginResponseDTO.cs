namespace crudoperationusingwebapi.Models
{
    public class LoginResponseDTO
    {
        public string token { get; set; }
        public int CustomerId { get; set; }
        public string message { get; set; }
    }
}
