using System.ComponentModel.DataAnnotations;

namespace WebAppCore.Models
{
    public class Login
    {
        [Required(ErrorMessage = "Employee Code is required")]
        [Display(Name = "Employee Code")]
        public string EMP_CODE { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public int Role { get; set; }
    }
}
