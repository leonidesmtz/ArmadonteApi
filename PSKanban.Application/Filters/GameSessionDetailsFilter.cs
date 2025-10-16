using PSKanban.Filters;

namespace PSKanban.Application.Filters
{
    /// <summary>
    /// Filters that apply to the GameSessionDetails table
    /// </summary>
    public class GameSessionDetailsFilter : IFilter
    {
        public int? GameSessionId { get; set; }
    }
}
