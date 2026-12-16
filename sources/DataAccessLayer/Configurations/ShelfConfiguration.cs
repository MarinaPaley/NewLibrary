// <copyright file="ShelfConfiguration.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace DataAccessLayer.Configurations
{
    using DataAccessLayer.Configurations.Abstractions;
    using Domain;

    /// <summary>
    /// Конфигурация правил отображения сущности <see cref="Shelf"/>) в таблицу БД.
    /// </summary>
    internal sealed class ShelfConfiguration : BaseNamedEntityConfiguration<Shelf>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ShelfConfiguration"/>.
        /// </summary>
        public ShelfConfiguration()
            : base(
                tableName: "Shelves",
                tableComment: "Книжные полки",
                nameComment: "Название полки",
                nameIsUnique: true)
        {
        }
    }
}
