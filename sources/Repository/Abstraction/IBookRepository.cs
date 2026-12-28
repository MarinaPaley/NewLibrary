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
        /// Поиск книг по подстроке названия.
        /// </summary>
        /// <param name="title"> Подстрока названия. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchByTitleAsync(string title, CancellationToken ct = default);

        /// <summary>
        /// Поиск книг по подстроке в имени, фамилии или отчестве автора.
        /// </summary>
        /// <param name="author"> Подстрока ФИО автора. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchByAuthorAsync(string author, CancellationToken ct = default);

        /// <summary>
        /// Поиск книг по подстроке названия издательства.
        /// </summary>
        /// <param name="publisher"> Подстрока названия издательства. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchByPublisherAsync(string publisher, CancellationToken ct = default);

        /// <summary>
        /// Поиск книг по подстроке названия жанра.
        /// </summary>
        /// <param name="genre"> Подстрока названия жанра. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchByGenreAsync(string genre, CancellationToken ct = default);

        /// <summary>
        /// Получает книгу по точному совпадению ISBN.
        /// </summary>
        /// <param name="isbn"> ISBN. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> GetByIsbnAsync(string isbn, CancellationToken ct = default);

        /// <summary>
        /// Поиск книг по подстроке названия и подстроке названия жанра.
        /// </summary>
        /// <param name="title"> Подстрока названия. </param>
        /// <param name="genre"> Подстрока названия жанра. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchByTitleAndGenreAsync(string title, string genre, CancellationToken ct = default);

        /// <summary>
        /// Поиск книг по подстроке названия и подстроке названия издательства.
        /// </summary>
        /// <param name="title"> Подстрока названия. </param>
        /// <param name="publisher"> Подстрока названия издательства. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchByTitleAndPublisherAsync(string title, string publisher, CancellationToken ct = default);

        /// <summary>
        /// Поиск книг по подстроке названия и подстроке названия полки.
        /// </summary>
        /// <param name="title"> Подстрока названия. </param>
        /// <param name="shelfName"> Подстрока названия полки. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchByTitleAndShelfAsync(string title, string shelfName, CancellationToken ct = default);

        /// <summary>
        /// Поиск книг по подстроке названия и подстроке ФИО автора.
        /// </summary>
        /// <param name="title"> Подстрока названия. </param>
        /// <param name="author"> Подстрока ФИО автора. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchByTitleAndAuthorAsync(string title, string author, CancellationToken ct = default);

        /// <summary>
        /// Поиск книг по подстроке ФИО автора и подстроке названия жанра.
        /// </summary>
        /// <param name="author"> Подстрока ФИО автора. </param>
        /// <param name="genre"> Подстрока названия жанра. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchByAuthorAndGenreAsync(string author, string genre, CancellationToken ct = default);

        /// <summary>
        /// Поиск книг по подстроке ФИО автора и подстроке названия издательства.
        /// </summary>
        /// <param name="author"> Подстрока ФИО автора. </param>
        /// <param name="publisher"> Подстрока названия издательства. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchByAuthorAndPublisherAsync(string author, string publisher, CancellationToken ct = default);

        /// <summary>
        /// Получает книги, расположенные на полке с заданным идентификатором.
        /// </summary>
        /// <param name="shelfId"> Идентификатор полки. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Книги на полке. </returns>
        Task<ISet<Book>> GetByShelfAsync(Guid shelfId, CancellationToken ct = default);

        /// <summary>
        /// Получает книги, расположенные на полке с заданным названием.
        /// </summary>
        /// <param name="shelfName"> Название полки. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Книги на полке. </returns>
        Task<ISet<Book>> GetByShelfNameAsync(string shelfName, CancellationToken ct = default);

        /// <summary>
        /// Получает книги, не привязанные ни к одной полке.
        /// </summary>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Книги без полки. </returns>
        Task<ISet<Book>> GetWithoutShelfAsync(CancellationToken ct = default);

        /// <summary>
        /// Выполняет поиск книг по произвольной комбинации фильтров.
        /// </summary>
        /// <param name="title"> Подстрока названия. </param>
        /// <param name="author"> Подстрока ФИО автора. </param>
        /// <param name="publisher"> Подстрока названия издательства. </param>
        /// <param name="genre"> Подстрока названия жанра. </param>
        /// <param name="isbn"> Точное значение ISBN. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные книги. </returns>
        Task<ISet<Book>> SearchAsync(
            string? title = null,
            string? author = null,
            string? publisher = null,
            string? genre = null,
            string? isbn = null,
            CancellationToken ct = default);
    }
}
