using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class OrderDetail
    {
        [Key]
        public int id { get; set; }

        [ForeignKey("Order")]
        public int order_id { get; set; }
        public virtual Order Order { get; set; }

        [ForeignKey("Product")]
        public int product_id { get; set; }
        public virtual Product Product { get; set; }

        public int quantity { get; set; }
        public decimal price { get; set; }
    }
}
