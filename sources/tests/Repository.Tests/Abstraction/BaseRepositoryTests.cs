// <copyright file="BaseRepositoryTests.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Tests.Abstraction
{
    using System;
    using DataAccessLayer;
    using Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

#pragma warning disable S3881 // IDisposable should be implemented correctly
    /// <summary>
    /// Базовый класс для тестов репозиториев.
    /// </summary>
    internal abstract class BaseRepositoryTests : IDisposable
    {
        private readonly ServiceProvider serviceProvider;
        private bool disposed;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BaseRepositoryTests"/>.
        /// </summary>
        protected BaseRepositoryTests()
        {
            this.serviceProvider = new ServiceCollection()
                .AddDbContext<DataContext>(options => options
                    .UseInMemoryDatabase($"RepoTest_{Guid.NewGuid()}")
                    .EnableDetailedErrors()
                    .EnableSensitiveDataLogging()
                    .LogTo(Console.WriteLine, LogLevel.Warning))
                .BuildServiceProvider();

            this.DataContext = this.serviceProvider.GetRequiredService<DataContext>();
        }

        /// <summary>
        /// Контекст доступа к данным.
        /// </summary>
        protected DataContext DataContext { get; }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (this.disposed)
            {
                return;
            }

            this.DataContext.Dispose();
            this.serviceProvider.Dispose();
            this.disposed = true;
        }

        /// <summary>
        /// Создаёт тестовую книгу с обязательными зависимостями.
        /// </summary>
        /// <param name="publisher"> Издательство. </param>
        /// <param name="author"> Автор. </param>
        /// <param name="name"> Название книги. </param>
        /// <param name="isbn"> ISBN. </param>
        /// <param name="genre"> Жанр. </param>
        /// <param name="shelf"> Полка. </param>
        /// <returns> Созданная книга. </returns>
        protected static Book CreateBook(
            Publisher publisher,
            Author author,
            string name = "Книга",
            string? isbn = null,
            Genre? genre = null,
            Shelf? shelf = null)
        {
            var book = new Book(name, 100, isbn, 2000, publisher, author);

            if (genre is not null)
            {
                _ = book.AddGenre(genre);
            }

            if (shelf is not null)
            {
                _ = book.AddShelf(shelf);
            }

            return book;
        }

        /// <summary>
        /// Очищает трекер изменений контекста.
        /// </summary>
        protected void ClearTracker() => this.DataContext.ChangeTracker.Clear();
#pragma warning restore S3881
    }
}
