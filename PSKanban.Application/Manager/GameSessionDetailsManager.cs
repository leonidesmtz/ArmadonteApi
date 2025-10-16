using PSKanban.Application.Manager.IManager;
using PSKanban.Domain.Entities;
using PSKanban.Domain.Repositories;
using PSKanban.Domain.ViewModels;
using PSKanban.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSKanban.Application.Manager
{
    /// <summary>
    /// It is GameSessionDetails for consulting, adding, updating and deleting the data of the GameSessionDetails entity.
    /// </summary>
    /// <param name="viewModel">The view model.</param>
    /// <returns></returns>
    public class GameSessionDetailsManager : BaseManager<GameSessionDetailsViewModel, GameSessionDetails>, IGameSessionDetailsManager
    {
        private readonly IGameSessionDetailsRepository _GameSessionDetailsRepository;

        public GameSessionDetailsManager(IGameSessionDetailsRepository repository) : base(repository)
        {
            _GameSessionDetailsRepository = repository;
        }

        /// <summary>
        /// Adds GameSessionDetails.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns></returns>
        public override GameSessionDetails AddConverter(GameSessionDetailsViewModel viewModel)
        {
            return new GameSessionDetails()
            {
                ScoreSession = viewModel.ScoreSession ?? 0,
                CollectionsCompleted = viewModel.CollectionsCompleted ?? 0,
                GamerTag = viewModel.GamerTag ?? string.Empty,
                GameStarted = viewModel.GameStarted ?? null,
                GameFinished = viewModel.GameFinished ?? null,
            };
        }

        /// <summary>
        /// consult GameSessionDetails
        /// </summary>
        /// <param name="entities">The entities.</param>
        /// <returns>
        /// records of GameSessionDetails
        /// </returns>
        public override List<GameSessionDetailsViewModel> CollectionConverter(List<GameSessionDetails> entities)
        {
            return entities.Select(e => new GameSessionDetailsViewModel
            {
                GameSessionId = e.GameSessionId,
                ScoreSession = e.ScoreSession,
                CollectionsCompleted = e.CollectionsCompleted,
                GamerTag = e.GamerTag,
                GameStarted = e.GameStarted,
                GameFinished = null,
            }).ToList();
        }

        /// <summary>
        /// consult GameSessionDetails
        /// </summary>
        /// <param name="entity">The entities.</param>
        /// <returns>
        /// 1 record of GameSessionDetails
        /// </returns>
        public override GameSessionDetailsViewModel SingleConverter(GameSessionDetails entity)
        {
            return new GameSessionDetailsViewModel()
            {
                ScoreSession = entity.ScoreSession,
                CollectionsCompleted = entity.CollectionsCompleted,
                GamerTag = entity.GamerTag,
                GameStarted = entity.GameStarted,
                GameFinished = entity.GameFinished,
            };
        }

        /// <summary>
        /// Updates GameSessionDetails
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <param name="entity">The entity.</param>
        /// <returns></returns>
        public override GameSessionDetails UpdatedConverter(GameSessionDetailsViewModel viewModel, GameSessionDetails entity)
        {
            entity.ScoreSession = viewModel.ScoreSession ?? 0;
            entity.CollectionsCompleted = viewModel.CollectionsCompleted ?? 0;
            entity.GamerTag = viewModel.GamerTag ?? string.Empty;
            entity.GameStarted = viewModel.GameStarted;
            entity.GameFinished = viewModel.GameFinished;

            return entity;
        }
    }
}