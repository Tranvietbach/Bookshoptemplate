using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class Token
    {
        [Key]
        public int id { get; set; }
        public string token_string { get; set; }
        public int user_id { get; set; }
    }
}
