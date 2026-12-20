// <copyright file="ShelfRepository.cs" company="Филипченко Марина Алексеевна">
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
    /// Репозиторий полок.
    /// </summary>
    public sealed class ShelfRepository : BaseRepository<Shelf>, IShelfRepository
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ShelfRepository"/>.
        /// </summary>
        /// <param name="dataContext"> Контекст доступа к данным. </param>
        /// <param name="logger"> Логгер. </param>
        public ShelfRepository(DataContext dataContext, ILogger<ShelfRepository> logger)
            : base(dataContext, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<Shelf?> GetByNameAsync(string name, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            var pattern = name.Trim();
            return await this.GetAll()
                .SingleOrDefaultAsync(shelf => shelf.Name == pattern, ct)
                .ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<ISet<Shelf>> SearchByNameAsync(string term, CancellationToken ct = default)
        {
            var query = this.GetAll();

            if (!string.IsNullOrWhiteSpace(term))
            {
                var pattern = term.Trim();
                query = query.Where(shelf => shelf.Name.Contains(pattern, StringComparison.CurrentCultureIgnoreCase));
            }

            return (await query.ToListAsync(ct).ConfigureAwait(false)).ToHashSet();
        }

        /// <inheritdoc/>
        protected override IQueryable<Shelf> GetAll(bool track = false)
        {
            var query = this.DataContext.Shelves
                .Include(shelf => shelf.Books);

            return track ? query : query.AsNoTracking();
        }
    }
}
