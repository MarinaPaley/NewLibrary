// <copyright file="PublisherConfiguration.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace DataAccessLayer.Configurations
{
    using DataAccessLayer.Configurations.Abstractions;
    using Domain;

    /// <summary>
    /// Конфигурация правил отображения сущности <see cref="Publisher"/> в таблицах БД.
    /// </summary>
    internal sealed class PublisherConfiguration : BaseNamedEntityConfiguration<Publisher>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="PublisherConfiguration "/>.
        /// </summary>
        public PublisherConfiguration()
            : base(
                  tableName: "Publishers",
                  tableComment: "Издательство",
                  nameComment: "Название издательства",
                  nameIsUnique: true)
        {
        }
    }
}
