namespace crudoperationusingwebapi.Models
{
    public class CustomerRegistrationDTO
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string phoneNumber { get; set; }
        public DateTime dateOfBirth { get; set; }
        public string password { get; set; }
    }
}
