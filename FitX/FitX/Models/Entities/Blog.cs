using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("Blogs")]
    public class Blog : BaseEntity
    {
       

        public string? BlogsTitle { get; set; }
        public string? BlogsDescription { get; set; }
        public string? BlogsCardImageUrl { get; set; }
        public string? BlogsCardEmployeeName { get; set; }
        public DateTimeOffset BlogsCardWorksHouse { get; set; }
        public string? BlogsCardTitle { get; set; }
        public string? BlogsCardDescription { get; set; }
        public string? BlogsCardButtonText { get; set; }
    }
}
