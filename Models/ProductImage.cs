using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class ProductImage
    {
        [Key]
        public int id { get; set; }
        public string image_url { get; set; }
        public DateTime created_at { get; set; }

        [ForeignKey("Product")]
        public int product_id { get; set; }
        public virtual Product Product { get; set; }
    }
}
