using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class ResetPassword
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; }

        [Required]
        public string Key { get; set; }

        [Required]
        public int Status { get; set; }
    }
}
