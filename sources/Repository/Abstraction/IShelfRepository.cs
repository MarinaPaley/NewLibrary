// <copyright file="IShelfRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Abstraction
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Domain;

    /// <summary>
    /// Репозиторий полок.
    /// </summary>
    public interface IShelfRepository : IRepository<Shelf>
    {
        /// <summary>
        /// Получает полку по точному названию.
        /// </summary>
        /// <param name="name"> Название. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Полка или <see langword="null"/>. </returns>
        Task<Shelf?> GetByNameAsync(string name, CancellationToken ct = default);

        /// <summary>
        /// Поиск полок по подстроке названия.
        /// </summary>
        /// <param name="term"> Подстрока. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные полки. </returns>
        Task<ISet<Shelf>> SearchByNameAsync(string term, CancellationToken ct = default);
    }
}
