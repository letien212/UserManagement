using System.ComponentModel.DataAnnotations;

namespace UserManagement.Models
{
    public class User
    {
        [Key]
        [Display(Name ="ID")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [Display(Name ="Full Name")]
        [StringLength(50, MinimumLength =3)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Date of birth is required")]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(30, MinimumLength = 3)]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Display(Name = "Phone number")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Phone number must be 10 digits")]
        public string PhoneNumber {  get; set; }

        [Required(ErrorMessage = "Address is required")]
        [Display(Name = "Address")]
        [StringLength(100, MinimumLength = 3)]
        public string Address { get; set; }

    }
}
