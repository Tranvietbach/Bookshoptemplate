using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class SearchHistory
    {
        [Key]
        public int id { get; set; }
        public string search_query { get; set; }
        public DateTime searched_at { get; set; }

        [ForeignKey("User")]
        public int user_id { get; set; }
        public virtual User User { get; set; }
    }
}
