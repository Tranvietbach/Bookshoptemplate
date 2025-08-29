using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class State
    {
        [Key]
        public int StateID { get; set; }
        public string StateName { get; set; }
        public string Abbreviation { get; set; }
        public ICollection<County> Counties { get; set; } = new List<County>();

    }
}
