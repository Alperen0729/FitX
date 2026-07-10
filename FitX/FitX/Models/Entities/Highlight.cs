using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("Highlights")]
    public class Highlight : BaseEntity
    {
      
        public string? HightlightUpperTitle { get; set; }
        public string? HightlightTitle { get; set; }
        public string? HightlightDescription { get; set; }

        public string? HighlightCardImage { get; set; }
        public string? HighlightCardTitle { get; set; }
        public string? HighlightCardDescription { get; set; }
        public string? HighlightCardButtonUrl { get; set; }
        public string? HighlightCardButtonTitle { get; set; }
    }
}
