using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PSKanban.Domain.Entities
{
    [Table("Activitie")]
    public class Activitie
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ActivityId { get; set; }

        [Column(TypeName = "varchar(200)")]
        public string? ActivityName { get; set; }

        [Column(TypeName = "varchar(200)")]
        public required string ActivityDescription { get; set; }
        public int StatusId{ get; set; }
        public DateTime? EngagementDate { get; set; }
        public int EstimatedHours { get; set; }
        public int ResponsibleId { get; set; }

        [ForeignKey("StatusId")]
        public virtual StatusCatalog? StatusCatalog { get; set; }

        [ForeignKey("ResponsibleId")]
        public virtual Responsible? Responsible { get; set; }
    }
}