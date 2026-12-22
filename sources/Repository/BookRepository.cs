// <copyright file="BookRepository.cs" company="Филипченко Марина Алексеевна">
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
    /// Репозиторий книг.
    /// </summary>
    public sealed class BookRepository : BaseRepository<Book>, IBookRepository
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BookRepository"/>.
        /// </summary>
        /// <param name="dataContext"> Контекст к БД. </param>
        /// <param name="logger"> Логгер. </param>
        public BookRepository(DataContext dataContext, ILogger<BookRepository> logger)
            : base(dataContext, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<ISet<Book>> SearchAsync(
            string? title = null,
            string? author = null,
            string? publisher = null,
            string? genre = null,
            string? isbn = null,
            CancellationToken ct = default)
        {
            var query = this.GetAll();

            if (!string.IsNullOrWhiteSpace(title))
            {
                var pattern = title.Trim();
                query = query.Where(book => book.Name.Contains(pattern, StringComparison.CurrentCultureIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(author))
            {
                var pattern = author.Trim();
                query = query.Where(book => book.Authors.Any(a =>
                    a.Name.Contains(pattern, StringComparison.CurrentCultureIgnoreCase)
                    || (a.FamilyName != null && a.FamilyName.Contains(pattern, StringComparison.CurrentCultureIgnoreCase))
                    || (a.Patronymic != null && a.Patronymic.Contains(pattern, StringComparison.CurrentCultureIgnoreCase))));
            }

            if (!string.IsNullOrWhiteSpace(publisher))
            {
                var pattern = publisher.Trim();
                query = query.Where(book => book.Publisher.Name.Contains(pattern, StringComparison.CurrentCultureIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                var pattern = genre.Trim();
                query = query.Where(book => book.Genre != null
                    && book.Genre.Name.Contains(pattern, StringComparison.CurrentCultureIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(isbn))
            {
                var pattern = isbn.Trim();
                query = query.Where(book => book.ISBN == pattern);
            }

            return (await query.ToListAsync(ct).ConfigureAwait(false)).ToHashSet();
        }

        /// <inheritdoc/>
        public async Task<ISet<Book>> GetByShelfAsync(Guid shelfId, CancellationToken ct = default)
        {
            return (await this.GetAll()
                .Where(book => book.Shelf != null && book.Shelf.Id == shelfId)
                .ToListAsync(ct)
                .ConfigureAwait(false))
                .ToHashSet();
        }

        /// <inheritdoc/>
        public async Task<ISet<Book>> GetByShelfNameAsync(string shelfName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(shelfName))
            {
                return new HashSet<Book>();
            }

            var pattern = shelfName.Trim();
            return (await this.GetAll()
                .Where(book => book.Shelf != null
                    && book.Shelf.Name.Contains(pattern, StringComparison.CurrentCultureIgnoreCase))
                .ToListAsync(ct)
                .ConfigureAwait(false))
                .ToHashSet();
        }

        /// <inheritdoc/>
        public async Task<ISet<Book>> GetWithoutShelfAsync(CancellationToken ct = default)
        {
            return (await this.GetAll()
                .Where(book => book.Shelf == null)
                .ToListAsync(ct)
                .ConfigureAwait(false))
                .ToHashSet();
        }

        /// <inheritdoc/>
        protected override IQueryable<Book> GetAll(bool track = false)
        {
            var query = this.DataContext.Books
                .Include(book => book.Publisher)
                .Include(book => book.Authors)
                .Include(book => book.Genre)
                .Include(book => book.Shelf);

            return track ? query : query.AsNoTracking();
        }
    }
}
