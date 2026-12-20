// <copyright file="IBookRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Abstraction
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Domain;

    /// <summary>
    /// Репозиторий книг с доменными запросами.
    /// </summary>
    public interface IBookRepository : IRepository<Book>
    {
        /// <summary>
        /// Поиск книг по совокупности критериев.
        /// </summary>
        /// <param name="title"> Подстрока названия. </param>
        /// <param name="author"> Подстрока ФИО автора. </param>
        /// <param name="publisher"> Подстрока названия издательства. </param>
        /// <param name="genre"> Подстрока названия жанра. </param>
        /// <param name="isbn"> Точное совпадение ISBN. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchAsync(
            string? title = null,
            string? author = null,
            string? publisher = null,
            string? genre = null,
            string? isbn = null,
            CancellationToken ct = default);

        /// <summary>
        /// Получает книги на полке.
        /// </summary>
        /// <param name="shelfId"> Идентификатор полки. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Книги на полке. </returns>
        Task<ISet<Book>> GetByShelfAsync(Guid shelfId, CancellationToken ct = default);

        /// <summary>
        /// Получает книги на полке по названию полки.
        /// </summary>
        /// <param name="shelfName"> Название полки. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Книги на полке. </returns>
        Task<ISet<Book>> GetByShelfNameAsync(string shelfName, CancellationToken ct = default);

        /// <summary>
        /// Получает книги без полки.
        /// </summary>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Книги, не привязанные ни к одной полке. </returns>
        Task<ISet<Book>> GetWithoutShelfAsync(CancellationToken ct = default);
    }
}
