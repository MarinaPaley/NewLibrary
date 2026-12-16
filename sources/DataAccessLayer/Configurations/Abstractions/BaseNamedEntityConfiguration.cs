// <copyright file="BaseNamedEntityConfiguration.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace DataAccessLayer.Configurations.Abstractions
{
    using Domain.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// Базовая конфигурация для поименованной сущности.
    /// </summary>
    /// <typeparam name="TEntity"> Целевой тип сущности. </typeparam>
    internal abstract class BaseNamedEntityConfiguration<TEntity> : BaseEntityConfiguration<TEntity>
        where TEntity : NamedEntity<TEntity>
    {
        private const int MaxNameLength = 50;

        private readonly string? comment;

        private readonly bool isUnique;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BaseNamedEntityConfiguration{TEntity}"/>.
        /// </summary>
        /// <param name="tableName"> Название таблицы. </param>
        /// <param name="tableComment"> Комментарий к таблице. </param>
        /// <param name="nameComment"> Комментарий для свойства <see cref="NamedEntity{TEntity}.Name"/>. </param>
        /// <param name="nameIsUnique">
        /// Показывает необходимость включения ограничения на уникальность для свойства <see cref="NamedEntity{TEntity}.Name"/>.
        /// </param>
        protected BaseNamedEntityConfiguration(
            string? tableName = null,
            string? tableComment = null,
            string? nameComment = null,
            bool nameIsUnique = false)
            : base(tableName, tableComment)
        {
            this.comment = nameComment;
            this.isUnique = nameIsUnique;
        }

        /// <inheritdoc/>
        public override void Configure(EntityTypeBuilder<TEntity> builder)
        {
            base.Configure(builder);

            _ = builder.Property(entity => entity.Name)
                .IsRequired()
                .HasMaxLength(MaxNameLength)
                .HasComment(this.comment ?? "Название");

            if (this.isUnique)
            {
                _ = builder.HasIndex(entity => entity.Name)
                    .IsUnique();
            }
        }
    }
}
