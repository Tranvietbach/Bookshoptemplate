using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class Bookspurchased
    {
        [Key]
        public int id { get; set; }

        [ForeignKey("BookDoc")]
        public int BookDocId { get; set; }
        public virtual BookDoc BookDoc { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public DateTime searched_at { get; set; }
    }
}
