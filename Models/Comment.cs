using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class Comment
    {
        [Key]
        public int id { get; set; }
        public int rating { get; set; }
        public string comment { get; set; }
        public DateTime created_at { get; set; }

        [ForeignKey("User")]
        public int user_id { get; set; }
        public virtual User User { get; set; }

        [ForeignKey("Product")]
        public int product_id { get; set; }
        public virtual Product Product { get; set; }
    }
}
