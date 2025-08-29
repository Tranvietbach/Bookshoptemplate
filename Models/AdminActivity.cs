using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class AdminActivity
    {
        [Key]
        public int id { get; set; }
        public string action_type { get; set; }
        public string action_details { get; set; }
        public DateTime action_time { get; set; }

        [ForeignKey("Admin")]
        public int admin_id { get; set; }
        public virtual Admin Admin { get; set; }
    }
}
