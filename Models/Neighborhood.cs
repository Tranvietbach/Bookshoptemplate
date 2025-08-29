using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class Neighborhood
    {
        [Key]
        public int NeighborhoodID { get; set; }
        public string NeighborhoodName { get; set; }
        public double XCoordinate { get; set; }
        public double YCoordinate { get; set; }


        [ForeignKey("City")]
        public int CityID { get; set; }
        public virtual City City { get; set; }
        public ICollection<Neighborhood> Neighborhoods { get; set; } = new List<Neighborhood>();

    }

}
