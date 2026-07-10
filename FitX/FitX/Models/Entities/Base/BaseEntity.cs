using System.ComponentModel.DataAnnotations;

namespace FitX.Models.Entities.Base
{
    public class BaseEntity
    {
        [Key]
        public Guid Id { get; set; }

        public DateTimeOffset? RegisterDate { get; set; }
    }
}
