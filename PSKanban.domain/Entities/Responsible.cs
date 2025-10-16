using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PSKanban.Domain.Entities
{
    [Table("Responsible")]
    public class Responsible
    {
        public Responsible()
        {
            Activitie = new HashSet<Activitie>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public required int ResponsibleId { get; set; }

        [Column(TypeName = "varchar(100)")]
        public required string ResponsibleName { get; set; }

        public virtual ICollection<Activitie> Activitie { get; set; }
    }
}