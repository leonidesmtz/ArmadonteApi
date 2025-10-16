using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PSKanban.Domain.Entities
{
    [Table("GameSessionDetails")]
    public class GameSessionDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GameSessionId { get; set; }

        public int ScoreSession { get; set; }

        public int CollectionsCompleted { get; set; }

        [Column(TypeName = "varchar(30)")]
        public required string GamerTag { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? GameStarted { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? GameFinished { get; set; }
    }
}