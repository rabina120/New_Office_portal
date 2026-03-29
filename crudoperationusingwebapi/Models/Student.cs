using System.ComponentModel.DataAnnotations;

namespace crudoperationusingwebapi.Models
{
    public class Student
    {            
        public int id { get; set; }
        [Required]
        public string studentName { get; set; }
        [Required]
        public string studentGender { get; set; }
        [Required]
        public string age { get; set; }
        [Required]
        public string standard { get; set; }
        [Required]
        public string fatherName { get; set; }
        
    }
}
