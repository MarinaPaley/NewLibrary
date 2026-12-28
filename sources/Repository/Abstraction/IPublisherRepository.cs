// <copyright file="IPublisherRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Abstraction
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Domain;

    /// <summary>
    /// Репозиторий издательств.
    /// </summary>
    public interface IPublisherRepository : IRepository<Publisher>
    {
        /// <summary>
        /// Получает издательство по точному названию.
        /// </summary>
        /// <param name="name"> Название. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Издательство или <see langword="null"/>. </returns>
        Task<Publisher?> GetByNameAsync(string name, CancellationToken ct = default);

        /// <summary>
        /// Поиск издательств по подстроке названия.
        /// </summary>
        /// <param name="term"> Подстрока. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные издательства. </returns>
        Task<ISet<Publisher>> SearchByNameAsync(string? term = null, CancellationToken ct = default);
    }
}
