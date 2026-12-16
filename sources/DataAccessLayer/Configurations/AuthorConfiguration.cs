// <copyright file="AuthorConfiguration.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace DataAccessLayer.Configurations
{
    using DataAccessLayer.Configurations.Abstractions;
    using Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// Конфигурация правил отображения сущности <see cref="Author"/> в таблицах БД.
    /// </summary>
    internal sealed class AuthorConfiguration : BaseNamedEntityConfiguration<Author>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="AuthorConfiguration"/>.
        /// </summary>
        public AuthorConfiguration()
            : base(
                  tableName: "Authors",
                  tableComment: "Авторы",
                  nameComment: "Имя")
        {
        }

        /// <inheritdoc/>
        public override void Configure(EntityTypeBuilder<Author> builder)
        {
            base.Configure(builder);

            _ = builder.Property(author => author.FamilyName)
                .HasColumnName("FamilyName")
                .HasMaxLength(25)
                .HasComment("Фамилия автора")
                .IsRequired(false);

            _ = builder.Property(author => author.Patronymic)
                .HasColumnName("Patronymic")
                .HasComment("Отчество автора")
                .HasMaxLength(25)
                 .IsRequired(false);

            _ = builder.Property(author => author.DateBirth)
                .HasComment("Дата рождения")
                .HasColumnType("date");

            _ = builder.Property(author => author.DateDeath)
                .HasComment("Дата смерти")
                .HasColumnType("date");

            _ = builder.HasMany(author => author.Books)
                .WithMany(book => book.Authors)
                .UsingEntity(j => j.ToTable(
                    "AuthorBook",
                    t => t.HasComment("Связь авторов и книг")));
        }
    }
}
