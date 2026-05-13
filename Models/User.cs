using System.ComponentModel.DataAnnotations;    

namespace FirstMVC.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; } = null!;

        public string Password { get; set; } = null!;   

        public string Email { get; set; } = null!;
    }
}
