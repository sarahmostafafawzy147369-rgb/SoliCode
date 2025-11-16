using System.ComponentModel.DataAnnotations;

namespace SoliCode.Models
{
    public class User
    {
        [Key]
        public int ID { get; set; }
        [Required(ErrorMessage ="Enterrrr Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Enterrrr Email ya ammm ")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Enterrrr Password ya baredd")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Select Gender")]
        public Gendar gendar { get; set; }
        [Required(ErrorMessage = "Select Role ")]
        public Role role { get; set; }  

    }
    public enum Gendar
    {
        Famale,
        male
    }
    public enum Role
    {
        Employee,
        Admin
    }
}
