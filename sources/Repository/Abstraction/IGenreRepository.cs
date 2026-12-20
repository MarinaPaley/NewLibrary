// <copyright file="IGenreRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Abstraction
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Domain;

    /// <summary>
    /// Репозиторий жанров.
    /// </summary>
    public interface IGenreRepository : IRepository<Genre>
    {
        /// <summary>
        /// Получает жанр по точному названию.
        /// </summary>
        /// <param name="name"> Название. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Жанр или <see langword="null"/>. </returns>
        Task<Genre?> GetByNameAsync(string name, CancellationToken ct = default);

        /// <summary>
        /// Поиск жанров по подстроке названия.
        /// </summary>
        /// <param name="term"> Подстрока. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные жанры. </returns>
        Task<ISet<Genre>> SearchByNameAsync(string? term = null, CancellationToken ct = default);
    }
}
