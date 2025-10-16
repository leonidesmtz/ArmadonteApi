using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PSKanban.Domain.Entities
{
    [Table("StatusCatalog")]
    public class StatusCatalog
    {
        public StatusCatalog() 
        { 
            Activitie = new HashSet<Activitie>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public required int StatusId { get; set; }

        [Column(TypeName = "varchar(100)")]
        public required string Description { get; set; }

        public virtual ICollection<Activitie> Activitie { get; set; }
    }
}