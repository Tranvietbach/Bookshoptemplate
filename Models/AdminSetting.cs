using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BookShopSqlServer.Models
{
    public class AdminSetting
    {
        [Key]
        public int SettingID { get; set; }
        public string SettingName { get; set; }
        public string SettingLanguage { get; set; }
        public string SettingColor { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [ForeignKey("Admin")]
        public int AdminID { get; set; }
        public virtual Admin Admin { get; set; }
    }
}
