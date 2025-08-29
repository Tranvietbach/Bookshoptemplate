using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class Message
    {
        [Key]
        public int id { get; set; }
        public string message { get; set; }
        public DateTime created_at { get; set; }
        public int senderorrecipienttype { get; set; }

        [ForeignKey("User")]
        public int senderorrecipientid { get; set; }
        public virtual User User { get; set; }
    }
}
