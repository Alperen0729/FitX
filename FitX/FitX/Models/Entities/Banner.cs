using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("Banners")]
    public class Banner : BaseEntity
    {
        
        public string? BannerTitle { get; set; }
        public string? BannerButtonTitle { get; set; }
        public string? BannerButtonUrl { get; set; }
    }
}
