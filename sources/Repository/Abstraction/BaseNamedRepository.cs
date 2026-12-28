// <copyright file="BaseNamedRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Abstraction
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using DataAccessLayer;
    using Domain.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Базовый репозиторий для именованных сущностей.
    /// Реализует поиск по имени через шаблонный метод <see cref="BuildSearchQuery"/>.
    /// </summary>
    /// <typeparam name="TEntity"> Тип именованной сущности. </typeparam>
    public abstract class BaseNamedRepository<TEntity> : BaseRepository<TEntity>, INamedRepository<TEntity>
        where TEntity : NamedEntity<TEntity>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BaseNamedRepository{TEntity}"/>.
        /// </summary>
        /// <param name="dataContext"> Контекст доступа к данным. </param>
        /// <param name="logger"> Логгер. </param>
        protected BaseNamedRepository(DataContext dataContext, ILogger logger)
        : base(dataContext, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<TEntity?> GetByNameAsync(string name, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            var pattern = name.Trim();
            return await this.GetAll()
                .SingleOrDefaultAsync(entity => entity.Name == pattern, ct)
                .ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<ISet<TEntity>> SearchByNameAsync(string? term = null, CancellationToken ct = default)
        {
            var query = this.GetAll();
            if (!string.IsNullOrWhiteSpace(term))
            {
                var pattern = term.Trim();
                query = this.BuildSearchQuery(query, pattern);
            }

            return (await query.ToListAsync(ct).ConfigureAwait(false)).ToHashSet();
        }

        /// <summary>
        /// Применяет фильтр по подстроке названия к запросу.
        /// Может переиспользоваться наследниками для составных поисков.
        /// </summary>
        /// <param name="query"> Базовый запрос. </param>
        /// <param name="pattern"> Поисковая подстрока. </param>
        /// <returns> Запрос с применённым фильтром. </returns>
        protected virtual IQueryable<TEntity> ApplyNameFilter(IQueryable<TEntity> query, string pattern)
        {
            return query.Where(entity => entity.Name.Contains(pattern, StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Строит запрос поиска по подстроке.
        /// По умолчанию ищет по свойству <see cref="NamedEntity{TEntity}.Name"/>.
        /// Наследники могут переопределить метод для расширения логики поиска.
        /// </summary>
        /// <param name="query"> Базовый запрос. </param>
        /// <param name="pattern"> Поисковая подстрока. </param>
        /// <returns> Модифицированный запрос. </returns>
        protected virtual IQueryable<TEntity> BuildSearchQuery(IQueryable<TEntity> query, string pattern)
        {
            return this.ApplyNameFilter(query, pattern);
        }
    }
}
