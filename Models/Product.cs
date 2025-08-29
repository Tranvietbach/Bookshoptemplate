using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class Product
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public int purchasescount { get; set; }
        public decimal price { get; set; }
        public int stock { get; set; }
        public string author { get; set; }

        [ForeignKey("Category")]
        public int category_id { get; set; }
        public virtual Category Category { get; set; }
    }
}
