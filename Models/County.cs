using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class County
    {
        [Key]
        public int CountyID { get; set; }
        public string CountyName { get; set; }

        [ForeignKey("State")]
        public int StateID { get; set; }
        public virtual State State { get; set; }
        public ICollection<City> Cities { get; set; } = new List<City>();

    }
}
