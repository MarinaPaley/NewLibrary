// <copyright file="INamedRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Abstraction
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Domain.Abstractions;

    /// <summary>
    /// Репозиторий для именованных сущностей.
    /// </summary>
    /// <typeparam name="TEntity"> Тип именованной сущности. </typeparam>
    public interface INamedRepository<TEntity> : IRepository<TEntity>
        where TEntity : NamedEntity<TEntity>
    {
        /// <summary>
        /// Получает сущность по точному названию.
        /// </summary>
        /// <param name="name"> Имя. </param>
        /// <param name="ct"> Cancellation Token. </param>
        /// <returns> Задача.</returns>
        Task<TEntity?> GetByNameAsync(string name, CancellationToken ct = default);

        /// <summary>
        /// Поиск сущностей по подстроке названия.
        /// </summary>
        /// <param name="term"> Термин.</param>
        /// <param name="ct"> Cancellation Token. </param>
        /// <returns> Задача. </returns>
        Task<ISet<TEntity>> SearchByNameAsync(string? term = null, CancellationToken ct = default);
    }
}
