using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PSKanban.Domain.Entities
{
    [Table("ImageCollection")]
    public class ImageCollection
    {
        [Key]
        [Column(TypeName = "varchar(20)")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public required string CollectionId { get; set; }

        [Column(TypeName = "varchar(200)")]
        public required string ImageUrl { get; set; }
    }
}
