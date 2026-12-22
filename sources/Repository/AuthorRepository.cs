// <copyright file="AuthorRepository.cs" company="Филипченко Марина Алексеевна">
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
    /// Репозиторий авторов.
    /// </summary>
    public sealed class AuthorRepository : BaseRepository<Author>, IAuthorRepository
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="AuthorRepository"/>.
        /// </summary>
        /// <param name="dataContext"> Контекст доступа к данным. </param>
        /// <param name="logger"> Логгер. </param>
        public AuthorRepository(DataContext dataContext, ILogger<AuthorRepository> logger)
            : base(dataContext, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<ISet<Author>> SearchAsync(string? term = null, CancellationToken ct = default)
        {
            var query = this.GetAll();

            if (!string.IsNullOrWhiteSpace(term))
            {
                var pattern = term.Trim();
                query = query.Where(author =>
                    author.Name.Contains(pattern, StringComparison.CurrentCultureIgnoreCase)
                    || (author.FamilyName != null && author.FamilyName.Contains(pattern, StringComparison.CurrentCultureIgnoreCase))
                    || (author.Patronymic != null && author.Patronymic.Contains(pattern, StringComparison.CurrentCultureIgnoreCase)));
            }

            return (await query.ToListAsync(ct).ConfigureAwait(false)).ToHashSet();
        }

        /// <inheritdoc/>
        public async Task<ISet<Author>> GetByBookAsync(Guid bookId, CancellationToken ct = default)
        {
            return (await this.GetAll()
                .Where(author => author.Books.Any(book => book.Id == bookId))
                .ToListAsync(ct)
                .ConfigureAwait(false))
                .ToHashSet();
        }

        /// <inheritdoc/>
        protected override IQueryable<Author> GetAll(bool track = false)
        {
            var query = this.DataContext.Authors
                .Include(author => author.Books);

            return track ? query : query.AsNoTracking();
        }
    }
}
