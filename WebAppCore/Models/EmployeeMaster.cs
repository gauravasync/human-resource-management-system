using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppCore.Models
{
    public class EmployeeMaster
    {
        public int USERID { get; set; }

        [Required(ErrorMessage = "Employee Code is requireds")]
        public string EMP_CODE { get; set; }

        [Required(ErrorMessage = "Employee Name is required")]
        public string EMP_NAME { get; set; }

        [Required(ErrorMessage = "Plant ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid Plant ID")]
        public int PLANTID { get; set; }
        public string PLANT_NAME { get; set; }
        public string? ProfilePhoto { get; set; }
        // Used only for form upload
        public IFormFile? PhotoFile { get; set; }
        public int Role { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Password is required")]
        public string PlainPassword { get; set; }       
        public string EncryptedPassword { get; set; }
    }
}
