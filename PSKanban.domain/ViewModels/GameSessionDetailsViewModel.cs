using System.ComponentModel.DataAnnotations;

namespace PSKanban.Domain.ViewModels
{
    /// <summary>
    /// This ViewModel was created for the data coming from the GameSessionDetails entity
    /// </summary>
    public class GameSessionDetailsViewModel
    {
        public int? GameSessionId { get; set; }
        public int? ScoreSession { get; set; }
        public int? CollectionsCompleted { get; set; }
        public string? GamerTag { get; set; }
        public DateTime? GameStarted { get; set; }
        public DateTime? GameFinished { get; set; }
    }
}