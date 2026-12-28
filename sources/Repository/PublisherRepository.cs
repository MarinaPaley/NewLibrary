// <copyright file="PublisherRepository.cs" company="Филипченко Марина Алексеевна">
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
    /// Репозиторий издательств.
    /// </summary>
    public sealed class PublisherRepository : BaseNamedRepository<Publisher>, IPublisherRepository
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="PublisherRepository"/>.
        /// </summary>
        /// <param name="dataContext"> Контекст доступа к данным. </param>
        /// <param name="logger"> Логгер. </param>
        public PublisherRepository(DataContext dataContext, ILogger<PublisherRepository> logger)
            : base(dataContext, logger)
        {
        }

        /// <inheritdoc/>
        protected override IQueryable<Publisher> GetAll(bool track = false)
        {
            var query = this.DataContext.Publishers;

            return track ? query : query.AsNoTracking();
        }
    }
}
