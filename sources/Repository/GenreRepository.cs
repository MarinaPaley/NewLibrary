// <copyright file="GenreRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository
{
    using System.Linq;
    using DataAccessLayer;
    using Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Repository.Abstraction;

    /// <summary>
    /// Репозиторий жанров.
    /// </summary>
    public sealed class GenreRepository : BaseNamedRepository<Genre>, IGenreRepository
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="GenreRepository"/>.
        /// </summary>
        /// <param name="dataContext"> Контекст доступа к данным. </param>
        /// <param name="logger"> Логгер. </param>
        public GenreRepository(DataContext dataContext, ILogger<GenreRepository> logger)
            : base(dataContext, logger)
        {
        }

        /// <inheritdoc/>
        protected override IQueryable<Genre> GetAll(bool track = false)
        {
            var query = this.DataContext.Genres;

            return track ? query : query.AsNoTracking();
        }
    }
}
