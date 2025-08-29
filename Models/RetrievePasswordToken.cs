using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class RetrievePasswordToken
    {
        [Key]
        public int Id { get; set; }

        public string Email { get; set; }

        public string Key { get; set; }

        public int Status { get; set; }
    }
}
