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
    using Staff;

    /// <summary>
    /// Репозиторий книг.
    /// </summary>
    public sealed class BookRepository : BaseNamedRepository<Book>, IBookRepository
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
        public Task<ISet<Book>> SearchByTitleAsync(string title, CancellationToken ct = default)
            => this.SearchByFilterAsync(title, this.ApplyNameFilter, ct);

        /// <inheritdoc/>
        public Task<ISet<Book>> SearchByAuthorAsync(string author, CancellationToken ct = default)
            => this.SearchByFilterAsync(author, ApplyAuthorFilter, ct);

        /// <inheritdoc/>
        public Task<ISet<Book>> SearchByPublisherAsync(string publisher, CancellationToken ct = default)
            => this.SearchByFilterAsync(publisher, ApplyPublisherFilter, ct);

        /// <inheritdoc/>
        public Task<ISet<Book>> SearchByGenreAsync(string genre, CancellationToken ct = default)
            => this.SearchByFilterAsync(genre, ApplyGenreFilter, ct);

        /// <inheritdoc/>
        public async Task<ISet<Book>> GetByIsbnAsync(string isbn, CancellationToken ct = default)
        {
            var pattern = isbn.Trim();
            var query = this.GetAll().Where(book => book.ISBN == pattern);
            return await ExecuteQueryAsync(query, ct).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public Task<ISet<Book>> SearchByTitleAndGenreAsync(string title, string genre, CancellationToken ct = default)
            => this.SearchByTwoFiltersAsync(title, genre, this.ApplyNameFilter, ApplyGenreFilter, ct);

        /// <inheritdoc/>
        public Task<ISet<Book>> SearchByTitleAndPublisherAsync(string title, string publisher, CancellationToken ct = default)
            => this.SearchByTwoFiltersAsync(title, publisher, this.ApplyNameFilter, ApplyPublisherFilter, ct);

        /// <inheritdoc/>
        public Task<ISet<Book>> SearchByTitleAndShelfAsync(string title, string shelfName, CancellationToken ct = default)
            => this.SearchByTwoFiltersAsync(title, shelfName, this.ApplyNameFilter, ApplyShelfFilter, ct);

        /// <inheritdoc/>
        public Task<ISet<Book>> SearchByTitleAndAuthorAsync(string title, string author, CancellationToken ct = default)
            => this.SearchByTwoFiltersAsync(title, author, this.ApplyNameFilter, ApplyAuthorFilter, ct);

        /// <inheritdoc/>
        public Task<ISet<Book>> SearchByAuthorAndGenreAsync(string author, string genre, CancellationToken ct = default)
            => this.SearchByTwoFiltersAsync(author, genre, ApplyAuthorFilter, ApplyGenreFilter, ct);

        /// <inheritdoc/>
        public Task<ISet<Book>> SearchByAuthorAndPublisherAsync(string author, string publisher, CancellationToken ct = default)
            => this.SearchByTwoFiltersAsync(author, publisher, ApplyAuthorFilter, ApplyPublisherFilter, ct);

        /// <inheritdoc/>
        public async Task<ISet<Book>> GetByShelfAsync(Guid shelfId, CancellationToken ct = default)
        {
            var data = this.GetAll()
                .Where(book => book.Shelf != null && book.Shelf.Id == shelfId);

            return await ExecuteQueryAsync(data, ct)
                .ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<ISet<Book>> GetByShelfNameAsync(string shelfName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(shelfName))
            {
                return new HashSet<Book>();
            }

            var pattern = shelfName.Trim();
            return await ExecuteQueryAsync(ApplyShelfFilter(this.GetAll(), pattern), ct)
                .ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<ISet<Book>> GetWithoutShelfAsync(CancellationToken ct = default)
        {
            return await ExecuteQueryAsync(
                this.GetAll().Where(book => book.Shelf == null),
                ct).ConfigureAwait(false);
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

            if (title.TrimOrNull() is string titlePattern)
            {
                query = this.ApplyNameFilter(query, titlePattern);
            }

            if (author.TrimOrNull() is string authorPattern)
            {
                query = ApplyAuthorFilter(query, authorPattern);
            }

            if (publisher.TrimOrNull() is string publisherPattern)
            {
                query = ApplyPublisherFilter(query, publisherPattern);
            }

            if (genre.TrimOrNull() is string genrePattern)
            {
                query = ApplyGenreFilter(query, genrePattern);
            }

            if (isbn.TrimOrNull() is string isbnPattern)
            {
                query = query.Where(book => book.ISBN == isbnPattern);
            }

            return await ExecuteQueryAsync(query, ct).ConfigureAwait(false);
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

        /// <summary>
        /// Применяет фильтр по авторам (поиск по имени, фамилии или отчеству).
        /// </summary>
        /// <param name="query"> Базовый запрос. </param>
        /// <param name="pattern"> Поисковая подстрока. </param>
        /// <returns> Запрос с применённым фильтром. </returns>
        private static IQueryable<Book> ApplyAuthorFilter(IQueryable<Book> query, string pattern)
        {
            return query.Where(book => book.Authors.Any(author =>
                ContainsIgnoreCase(author.Name, pattern)
                || ContainsIgnoreCase(author.FamilyName, pattern)
                || ContainsIgnoreCase(author.Patronymic, pattern)));
        }

        /// <summary>
        /// Применяет фильтр по названию издательства.
        /// </summary>
        /// <param name="query"> Базовый запрос. </param>
        /// <param name="pattern"> Поисковая подстрока. </param>
        /// <returns> Запрос с применённым фильтром. </returns>
        private static IQueryable<Book> ApplyPublisherFilter(IQueryable<Book> query, string pattern)
        {
            return query.Where(book => ContainsIgnoreCase(book.Publisher.Name, pattern));
        }

        /// <summary>
        /// Применяет фильтр по названию жанра.
        /// </summary>
        /// <param name="query"> Базовый запрос. </param>
        /// <param name="pattern"> Поисковая подстрока. </param>
        /// <returns> Запрос с применённым фильтром. </returns>
        private static IQueryable<Book> ApplyGenreFilter(IQueryable<Book> query, string pattern)
        {
            return query.Where(book => book.Genre != null
                && ContainsIgnoreCase(book.Genre.Name, pattern));
        }

        /// <summary>
        /// Применяет фильтр по названию полки.
        /// </summary>
        /// <param name="query"> Базовый запрос. </param>
        /// <param name="pattern"> Поисковая подстрока. </param>
        /// <returns> Запрос с применённым фильтром. </returns>
        private static IQueryable<Book> ApplyShelfFilter(IQueryable<Book> query, string pattern)
        {
            return query.Where(book => book.Shelf != null
                && ContainsIgnoreCase(book.Shelf.Name, pattern));
        }

        /// <summary>
        /// Выполняет запрос и возвращает результат в виде множества.
        /// </summary>
        /// <param name="query"> Запрос. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Множество книг. </returns>
        private static async Task<ISet<Book>> ExecuteQueryAsync(IQueryable<Book> query, CancellationToken ct)
        {
            return (await query.ToListAsync(ct).ConfigureAwait(false)).ToHashSet();
        }

        /// <summary>
        /// Сравнивает паттерн без учета регистра.
        /// </summary>
        /// <param name="source"> Источник. </param>
        /// <param name="pattern"> Паттерн. </param>
        /// <returns> <see langword="true"/>, если равны, иначе - <see langword="false"/>.</returns>
        private static bool ContainsIgnoreCase(string? source, string pattern)
            => source?.Contains(pattern, StringComparison.CurrentCultureIgnoreCase) == true;

        /// <summary>
        /// Выполняет поиск по одному фильтру.
        /// </summary>
        /// <param name="term"> Поисковая подстрока. </param>
        /// <param name="filter"> Фильтр, применяемый к запросу. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        private Task<ISet<Book>> SearchByFilterAsync(
            string term,
            Func<IQueryable<Book>, string, IQueryable<Book>> filter,
            CancellationToken ct)
        {
            var pattern = term.Trim();
            var query = filter(this.GetAll(), pattern);
            return ExecuteQueryAsync(query, ct);
        }

        /// <summary>
        /// Выполняет поиск по двум последовательно применяемым фильтрам.
        /// </summary>
        /// <param name="firstTerm"> Первая поисковая подстрока. </param>
        /// <param name="secondTerm"> Вторая поисковая подстрока. </param>
        /// <param name="firstFilter"> Первый фильтр. </param>
        /// <param name="secondFilter"> Второй фильтр. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        private Task<ISet<Book>> SearchByTwoFiltersAsync(
            string firstTerm,
            string secondTerm,
            Func<IQueryable<Book>, string, IQueryable<Book>> firstFilter,
            Func<IQueryable<Book>, string, IQueryable<Book>> secondFilter,
            CancellationToken ct)
        {
            var firstPattern = firstTerm.Trim();
            var secondPattern = secondTerm.Trim();
            var query = firstFilter(this.GetAll(), firstPattern);
            query = secondFilter(query, secondPattern);
            return ExecuteQueryAsync(query, ct);
        }
    }
}
