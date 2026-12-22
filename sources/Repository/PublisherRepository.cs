// <copyright file="PublisherRepository.cs" company="Филипченко Марина Алексеевна">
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
    /// Репозиторий издательств.
    /// </summary>
    public sealed class PublisherRepository : BaseRepository<Publisher>, IPublisherRepository
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="PublisherRepository"/>.
        /// </summary>
        /// <param name="dataContext"> Контекст доступа к данным. </param>
        /// <param name="logger"> Логгер. </param>
        public PublisherRepository(DataContext dataContext, ILogger<PublisherRepository> logger)
            : base(dataContext, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<Publisher?> GetByNameAsync(string name, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            var pattern = name.Trim();
            return await this.GetAll()
                .SingleOrDefaultAsync(publisher => publisher.Name == pattern, ct)
                .ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<ISet<Publisher>> SearchByNameAsync(string? term = null, CancellationToken ct = default)
        {
            var query = this.GetAll();

            if (!string.IsNullOrWhiteSpace(term))
            {
                var pattern = term.Trim();
                query = query.Where(publisher => publisher.Name.Contains(pattern, StringComparison.CurrentCultureIgnoreCase));
            }

            return (await query.ToListAsync(ct).ConfigureAwait(false)).ToHashSet();
        }

        /// <inheritdoc/>
        protected override IQueryable<Publisher> GetAll(bool track = false)
        {
            var query = this.DataContext.Publishers
                .Include(publisher => publisher.Books);

            return track ? query : query.AsNoTracking();
        }
    }
}
