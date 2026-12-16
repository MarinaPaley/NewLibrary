// <copyright file="BookConfiguration.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace DataAccessLayer.Configurations
{
    using DataAccessLayer.Configurations.Abstractions;
    using Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// Конфигурация правил отображения сущности (<see cref="Book"/>) в таблицу БД.
    /// </summary>
    internal sealed class BookConfiguration : BaseNamedEntityConfiguration<Book>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BookConfiguration"/>.
        /// </summary>
        public BookConfiguration()
            : base(
                 tableName: "Books",
                 tableComment: "Книги",
                 nameComment: "Название книги")
        {
        }

        /// <inheritdoc/>
        public override void Configure(EntityTypeBuilder<Book> builder)
        {
            base.Configure(builder);

            _ = builder.Property(book => book.Pages)
               .IsRequired()
               .HasComment("Количество страниц");

            _ = builder.Property(book => book.ISBN)
                .IsRequired(false)
                .HasMaxLength(25)
                .HasComment("ISBN");

            _ = builder.Property(book => book.Year)
               .IsRequired(true)
               .HasComment("Год издания");

            _ = builder.HasOne(book => book.Publisher)
                .WithMany(publisher => publisher.Books)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired(true);

            _ = builder.HasOne(book => book.Genre)
                .WithMany(genre => genre.Books)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            _ = builder.HasOne(book => book.Shelf)
                .WithMany(shelf => shelf.Books)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            _ = builder.HasIndex(book => book.ISBN)
                .IsUnique()
                .HasDatabaseName("IX_Books_ISBN");
        }
    }
}
