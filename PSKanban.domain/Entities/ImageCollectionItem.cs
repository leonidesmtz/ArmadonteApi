using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PSKanban.Domain.Entities
{
    [Table("ImageCollectionItem")]
    [Keyless]
    public class ImageCollectionItem
    {
        [Column(TypeName = "varchar(20)")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public required string CollectionItemId { get; set; }

        [Column(TypeName = "varchar(20)")]
        [ForeignKey(nameof(ImageCollection))]
        public required string CollectionId { get; set; }

        [Column(TypeName = "varchar(200)")]
        public string? ImageItemUrl { get; set; }

        public virtual ImageCollection? ImageCollection { get; set; }
    }
}