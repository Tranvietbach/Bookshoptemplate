using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{

    public class BookDoc
    {
        [Key]
        public int id { get; set; }
        public string namebook { get; set; }
        public string author { get; set; }
        public int price { get; set; }
        public int view { get; set; }
        public DateTime searched_at { get; set; }
    }

}
