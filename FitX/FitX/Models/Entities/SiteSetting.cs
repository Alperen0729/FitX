using FitX.Models.Entities.Base;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("SiteSettings")]
    public class SiteSetting : BaseEntity
    {
   
        public string? LogoUrl { get; set; }
        public string? LogoTitle { get; set; }
        public string? TopBarEmail { get; set; }
        public string? TopBarWorkHouse { get; set; }
        public string? LoginUrl { get; set; }
        public string? RegisterUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? LinkedInUrl { get; set; }



    }
}
