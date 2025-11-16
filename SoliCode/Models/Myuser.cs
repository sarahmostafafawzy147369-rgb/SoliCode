using System.ComponentModel.DataAnnotations;

namespace SoliCode.Models
{
    public class Myuser
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Enter Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Enter Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Enter Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Select Gender")]
        public Gender Gender { get; set; }  // صححنا الاسم من gendar لـ Gender

        [Required(ErrorMessage = "Select Role")]
        public Roler Role { get; set; }     // صححنا الاسم من role لـ Role
    }

    public enum Gender
    {
        Female,
        Male
    }

    public enum Roler
    {
        Employee,
        Admin
    }
}
