// <copyright file="ShelfRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository
{
    using System.Linq;
    using DataAccessLayer;
    using Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Repository.Abstraction;

    /// <summary>
    /// Репозиторий полок.
    /// </summary>
    public sealed class ShelfRepository : BaseNamedRepository<Shelf>, IShelfRepository
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ShelfRepository"/>.
        /// </summary>
        /// <param name="dataContext"> Контекст доступа к данным. </param>
        /// <param name="logger"> Логгер. </param>
        public ShelfRepository(DataContext dataContext, ILogger<ShelfRepository> logger)
            : base(dataContext, logger)
        {
        }

        /// <inheritdoc/>
        protected override IQueryable<Shelf> GetAll(bool track = false)
        {
            var query = this.DataContext.Shelves;

            return track ? query : query.AsNoTracking();
        }
    }
}
