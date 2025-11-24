using System.ComponentModel.DataAnnotations;

namespace PontoAzul.DTO
{
    public class UserPasswordDTO
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public string NewPassword { get; set; }
    }
}
