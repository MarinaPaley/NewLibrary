// <copyright file="DataContext.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

#pragma warning disable CS8618

namespace DataAccessLayer
{
    using System.Reflection;
    using Domain;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Контекст подключения к БД.
    /// </summary>
    public sealed class DataContext : DbContext
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="DataContext"/>.
        /// </summary>
        /// <param name="options"> Опции настройки контекста. </param>
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Авторы.
        /// </summary>
        public DbSet<Author> Authors { get; init; }

        /// <summary>
        /// Книги.
        /// </summary>
        public DbSet<Book> Books { get; init; }

        /// <summary>
        /// Полки.
        /// </summary>
        public DbSet<Shelf> Shelves { get; init; }

        /// <summary>
        /// Издательства.
        /// </summary>
        public DbSet<Publisher> Publishers { get; init; }

        /// <summary>
        /// Жанры.
        /// </summary>
        public DbSet<Genre> Genres { get; init; }

        /// <inheritdoc/>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            _ = modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}

#pragma warning restore CS8618
