using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class Payment
    {
        [Key]
        public int id { get; set; }
        public string payment_method { get; set; }
        public DateTime payment_date { get; set; }

        [ForeignKey("Order")]
        public int order_id { get; set; }
        public virtual Order Order { get; set; }
    }
}
