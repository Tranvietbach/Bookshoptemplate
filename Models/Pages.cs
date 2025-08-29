using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class Pages
    {
        [Key]
        public int id { get; set; }

        [ForeignKey("BookDoc")]
        public int BookDocId { get; set; }
        public virtual BookDoc BookDoc { get; set; }

        public string textpage { get; set; }
        public DateTime searched_at { get; set; }
    }
}
