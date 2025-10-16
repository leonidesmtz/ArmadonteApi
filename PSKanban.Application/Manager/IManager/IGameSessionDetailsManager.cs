using PSKanban.Manager.IManager;
using PSKanban.Domain.Entities;
using PSKanban.Domain.ViewModels;

namespace PSKanban.Application.Manager.IManager
{
    public interface IGameSessionDetailsManager : IBaseManager<GameSessionDetailsViewModel, GameSessionDetails>
    {
    }
}
