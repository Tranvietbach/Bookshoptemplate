using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class City
    {
        [Key]
        public int CityID { get; set; }
        public string CityName { get; set; }

        [ForeignKey("County")]
        public int CountyID { get; set; }
        public virtual County County { get; set; }
    }
}
