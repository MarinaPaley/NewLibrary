// <copyright file="IRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Abstraction
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using System.Threading;
    using System.Threading.Tasks;
    using Domain.Abstractions;

    /// <summary>
    /// Интерфейс репозитория.
    /// </summary>
    /// <typeparam name="TEntity"> Целевой тип сущности. </typeparam>
    public interface IRepository<TEntity>
        where TEntity : class, IEntity
    {
        /// <summary>
        /// Находит сущность по идентификатору.
        /// </summary>
        /// <param name="id"> Идентификатор сущности. </param>
        /// <param name="track"> Отслеживать ли изменения?. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Сущность. </returns>
        Task<TEntity?> GetAsync(Guid id, bool track = false, CancellationToken ct = default);

        /// <summary>
        /// Обновление сущности.
        /// </summary>
        /// <param name="entity"> Сущность. </param>
        /// <param name="saveNow"> Надо ли сохранять сущность после изменения. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Контекст доступа к сущности. </returns>
        Task<TEntity> UpdateAsync(TEntity entity, bool saveNow = true, CancellationToken ct = default);

        /// <summary>
        /// Удаление сущности.
        /// </summary>
        /// <param name="id"> Идентификатор удаляемой сущности. </param>
        /// <param name="saveNow"> Надо ли сохранять сущность после изменения. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> <see langword="true"/>, если удалили, иначе - <see langword="false"/>. </returns>
        Task<bool> DeleteAsync(Guid id, bool saveNow = true, CancellationToken ct = default);

        /// <summary>
        /// Удаление сущности.
        /// </summary>
        /// <param name="entity"> Сущность. </param>
        /// <param name="saveNow"> Надо ли сохранять сущность после изменения. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> <see langword="true"/>, если удалили, иначе - <see langword="false"/>. </returns>
        Task<bool> DeleteAsync(TEntity entity, bool saveNow = true, CancellationToken ct = default);

        /// <summary>
        /// Создает сущность.
        /// </summary>
        /// <param name="entity"> Сущность. </param>
        /// <param name="saveNow"> Надо ли сохранять сущность после изменения. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Контекст доступа к сущности. </returns>
        Task<TEntity> CreateAsync(TEntity entity, bool saveNow = true, CancellationToken ct = default);

        /// <summary>
        /// Поиск множества сущностей по предикату (<paramref name="predicate"/>).
        /// </summary>
        /// <param name="predicate"> Предикат, которому должна удовлетворять сущность. </param>
        /// <returns> Множество всех сущностей. </returns>
        IEnumerable<TEntity> Filter(Expression<Func<TEntity, bool>>? predicate = null);

        /// <summary>
        /// Поиск сущности по предикату (<paramref name="predicate"/>).
        /// </summary>
        /// <param name="predicate"> Предикат, которому должна удовлетворять сущность. </param>
        /// <param name="track"> Отслеживать ли изменения?. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Сущность или <see langword="null"/>. </returns>
        Task<TEntity?> FindAsync(
            Expression<Func<TEntity, bool>> predicate,
            bool track = false,
            CancellationToken ct = default);
    }
}
