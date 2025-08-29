using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class Category
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
    }
}
