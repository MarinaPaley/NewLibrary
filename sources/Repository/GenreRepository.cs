// <copyright file="GenreRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using DataAccessLayer;
    using Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Repository.Abstraction;

    /// <summary>
    /// Репозиторий жанров.
    /// </summary>
    public sealed class GenreRepository : BaseRepository<Genre>, IGenreRepository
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
        public async Task<Genre?> GetByNameAsync(string name, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            var pattern = name.Trim();
            return await this.GetAll()
                .SingleOrDefaultAsync(genre => genre.Name == pattern, ct)
                .ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<ISet<Genre>> SearchByNameAsync(string? term = null, CancellationToken ct = default)
        {
            var query = this.GetAll();

            if (!string.IsNullOrWhiteSpace(term))
            {
                var pattern = term.Trim();
                query = query.Where(genre => genre.Name.Contains(pattern, StringComparison.CurrentCultureIgnoreCase));
            }

            return (await query.ToListAsync(ct).ConfigureAwait(false)).ToHashSet();
        }

        /// <inheritdoc/>
        protected override IQueryable<Genre> GetAll(bool track = false)
        {
            var query = this.DataContext.Genres
                .Include(genre => genre.Books);

            return track ? query : query.AsNoTracking();
        }
    }
}
