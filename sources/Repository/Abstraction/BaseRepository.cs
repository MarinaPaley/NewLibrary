// <copyright file="BaseRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

#pragma warning disable CA1848 // Use the LoggerMessage delegates
#pragma warning disable CA2254 // Template should be a static expression
#pragma warning disable CA1873 // Avoid potentially expensive logging

namespace Repository.Abstraction
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Threading;
    using System.Threading.Tasks;
    using DataAccessLayer;
    using Domain.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Базовый класс репозиториев.
    /// </summary>
    /// <typeparam name="TEntity"> Целевой тип сущности. </typeparam>
    public abstract class BaseRepository<TEntity> : IRepository<TEntity>
        where TEntity : class, IEntity
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BaseRepository{TEntity}"/>.
        /// </summary>
        /// <param name="dataContext"> Контекст доступа к данным. </param>
        /// <param name="logger"> Логгер. </param>
        /// <exception cref="ArgumentNullException">
        /// В случае если <paramref name="dataContext"/> или <paramref name="logger"/> – <see langword="null"/>.
        /// </exception>
        protected BaseRepository(DataContext dataContext, ILogger logger)
        {
            this.DataContext = dataContext
                ?? throw new ArgumentNullException(nameof(dataContext));

            this.Logger = logger
                ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Контекст доступа к данным.
        /// </summary>
        protected DataContext DataContext { get; }

        /// <summary>
        /// Логгер.
        /// </summary>
        protected ILogger Logger { get; }

        /// <inheritdoc/>
        public async Task<TEntity> CreateAsync(TEntity entity, bool saveNow = true, CancellationToken ct = default)
        {
            var result = this.DataContext.Add(entity).Entity;
            _ = await this.SaveAsync(saveNow, ct).ConfigureAwait(false);
            return result;
        }

        /// <inheritdoc/>
        public async Task<bool> DeleteAsync(Guid id, bool saveNow = true, CancellationToken ct = default)
        {
            this.Logger.LogTrace("Начинаем удалять сущность с ID = {Id}.", id);

            try
            {
                var existing = await this.FindAsync(e => e.Id == id, track: true, ct: ct)
                    .ConfigureAwait(false);

                if (existing is null)
                {
                    this.Logger.LogWarning(
                        "Сущность с ID = {Id} не найдена при удалении.",
                        id);
                    return false;
                }

                var entry = this.DataContext.Entry(existing);
                if (entry.State == EntityState.Detached)
                {
                    this.DataContext.Attach(existing);
                }

                _ = this.DataContext.Remove(existing);
                return await this.SaveAsync(saveNow, ct).ConfigureAwait(false) != 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                this.Logger.LogError(
                    exception,
                    "Ошибка при удалении сущности с ID = {Id}.",
                    id);
                return false;
            }
        }

        /// <inheritdoc/>
        public async Task<bool> DeleteAsync(TEntity entity, bool saveNow = true, CancellationToken ct = default)
        {
            if (entity is null)
            {
                return false;
            }

            return await this.DeleteAsync(entity.Id, saveNow, ct).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public IEnumerable<TEntity> Filter(Expression<Func<TEntity, bool>>? predicate = null)
        {
            return predicate is not null
                ? this.GetAll().Where(predicate)
                : this.GetAll();
        }

        /// <inheritdoc/>
        public async Task<TEntity?> FindAsync(
            Expression<Func<TEntity, bool>> predicate,
            bool track = false,
            CancellationToken ct = default)
        {
            return await this.GetAll(track)
                .FirstOrDefaultAsync(predicate, ct)
                .ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<TEntity?> GetAsync(Guid id, bool track = false, CancellationToken ct = default)
        {
            return await this.FindAsync(entity => entity.Id == id, track, ct).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<TEntity> UpdateAsync(TEntity entity, bool saveNow = true, CancellationToken ct = default)
        {
            var result = this.DataContext.Update(entity).Entity;
            _ = await this.SaveAsync(saveNow, ct).ConfigureAwait(false);
            return result;
        }

        /// <summary>
        /// Получение всех сущностей.
        /// </summary>
        /// <param name="track"> Отслеживать ли изменения?. </param>
        /// <returns> Множество всех сущностей. </returns>
        protected abstract IQueryable<TEntity> GetAll(bool track = false);

        /// <summary>
        /// Сохраняет контекст в БД.
        /// </summary>
        /// <param name="saveNow"> Надо ли сохранять сущность после изменения. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Количество изменённых сущностей. </returns>
        private async Task<int> SaveAsync(bool saveNow = true, CancellationToken ct = default)
        {
            return saveNow
                ? await this.DataContext.SaveChangesAsync(ct).ConfigureAwait(false)
                : 0;
        }
    }
}

#pragma warning restore CA2254 // Template should be a static expression
#pragma warning restore CA1848 // Use the LoggerMessage delegates
#pragma warning restore CA1873 // Avoid potentially expensive logging
