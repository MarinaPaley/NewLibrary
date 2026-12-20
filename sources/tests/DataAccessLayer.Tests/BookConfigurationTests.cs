// <copyright file="BookConfigurationTests.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace DataAccessLayer.Tests
{
    using System;
    using System.Linq;
    using DataAccessLayer.Tests.Abstraction;
    using Domain;
    using Microsoft.EntityFrameworkCore;
    using NUnit.Framework;

    /// <summary>
    /// Тесты для <see cref="DataAccessLayer.Configurations.BookConfiguration"/>.
    /// </summary>
    [TestFixture]
    internal sealed class BookConfigurationTests : BaseConfigurationTests
    {
        [Test]
        public void Create_Minimal_Success()
        {
            var author = new Author("Толстой", "Лев");
            var publisher = new Publisher("Издательство");
            var book = new Book("Война и мир", 1300, isbn: null, 1869, publisher, author);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var result = this.DataContext.Books.SingleOrDefault(b => b.Id == book.Id);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.Name, Is.EqualTo("Война и мир"));
                Assert.That(result.Pages, Is.EqualTo(1300));
                Assert.That(result.ISBN, Is.Null);
                Assert.That(result.Year, Is.EqualTo(1869));
            }
        }

        [Test]
        public void Create_GeneratesNonEmptyId_Success()
        {
            var author = new Author("Т", "Л");
            var publisher = new Publisher("Издательство");
            var book = new Book("Книга", 100, isbn: null, 2000, publisher, author);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();

            Assert.That(book.Id, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void Create_WithAllFields_Success()
        {
            var author = new Author("Толстой", "Лев");
            var publisher = new Publisher("Издательство");
            var genre = new Genre("Роман");
            var shelf = new Shelf("Классика");
            var book = new Book("Война и мир", 1300, "978-5-17-090212-4", 1869, publisher, author);
            _ = book.AddGenre(genre);
            _ = book.AddShelf(shelf);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var result = this.DataContext.Books
                .Include(b => b.Publisher)
                .Include(b => b.Authors)
                .Include(b => b.Genre)
                .Include(b => b.Shelf)
                .Single(b => b.Id == book.Id);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Publisher.Id, Is.EqualTo(publisher.Id));
                Assert.That(result.Authors.Single().Id, Is.EqualTo(author.Id));
                Assert.That(result.Genre?.Id, Is.EqualTo(genre.Id));
                Assert.That(result.Shelf?.Id, Is.EqualTo(shelf.Id));
                Assert.That(result.ISBN, Is.EqualTo("978-5-17-090212-4"));
            }
        }

        [Test]
        public void Book_ISBN_ConfiguredAsUnique()
        {
            var entityType = this.DataContext.Model.FindEntityType(typeof(Book))!;
            var index = entityType.GetIndexes()
                .SingleOrDefault(i => i.IsUnique
                    && i.Properties.Count == 1
                    && string.Equals(i.Properties[0].Name, nameof(Book.ISBN), StringComparison.Ordinal));

            Assert.That(index, Is.Not.Null, "ISBN должен иметь уникальный индекс");
        }

        [Test]
        public void Book_Publisher_ForeignKey_IsRequired_WithNoAction()
        {
            var entityType = this.DataContext.Model.FindEntityType(typeof(Book))!;
            var foreignKey = entityType.GetForeignKeys()
                .Single(f => f.PrincipalEntityType.ClrType == typeof(Publisher));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(foreignKey.IsRequired, Is.True);
                Assert.That(foreignKey.DeleteBehavior, Is.EqualTo(DeleteBehavior.NoAction));
            }
        }

        [Test]
        public void Book_Genre_ForeignKey_IsOptional_WithNoAction()
        {
            var entityType = this.DataContext.Model.FindEntityType(typeof(Book))!;
            var foreignKey = entityType.GetForeignKeys()
                .Single(f => f.PrincipalEntityType.ClrType == typeof(Genre));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(foreignKey.IsRequired, Is.False);
                Assert.That(foreignKey.DeleteBehavior, Is.EqualTo(DeleteBehavior.NoAction));
            }
        }

        [Test]
        public void Book_Shelf_ForeignKey_IsOptional_WithNoAction()
        {
            var entityType = this.DataContext.Model.FindEntityType(typeof(Book))!;
            var foreignKey = entityType.GetForeignKeys()
                .Single(f => f.PrincipalEntityType.ClrType == typeof(Shelf));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(foreignKey.IsRequired, Is.False);
                Assert.That(foreignKey.DeleteBehavior, Is.EqualTo(DeleteBehavior.NoAction));
            }
        }

        [Test]
        public void AuthorBook_ManyToMany_JoinTableConfigured()
        {
            var authorType = this.DataContext.Model.FindEntityType(typeof(Author))!;
            var bookType = this.DataContext.Model.FindEntityType(typeof(Book))!;

            var authorToBook = authorType.GetSkipNavigations()
                .Single(n => n.TargetEntityType == bookType);
            var bookToAuthor = bookType.GetSkipNavigations()
                .Single(n => n.TargetEntityType == authorType);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(authorToBook.JoinEntityType.GetTableName(), Is.EqualTo("AuthorBook"));
                Assert.That(bookToAuthor.JoinEntityType.GetTableName(), Is.EqualTo("AuthorBook"));
            }
        }

        [Test]
        public void Read_WithIncludes_ReturnsAllRelations()
        {
            var author = new Author("Т", "Л");
            var publisher = new Publisher("Издательство");
            var genre = new Genre("Роман");
            var book = new Book("Книга", 100, isbn: null, 2000, publisher, author);
            _ = book.AddGenre(genre);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var result = this.DataContext.Books
                .Include(b => b.Authors)
                .Include(b => b.Genre)
                .Single(b => b.Id == book.Id);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Authors, Has.Count.EqualTo(1));
                Assert.That(result.Genre, Is.Not.Null);
            }
        }

        [Test]
        public void Update_Name_Persists()
        {
            var author = new Author("Т", "Л");
            var publisher = new Publisher("Издательство");
            var book = new Book("Старое", 100, isbn: null, 2000, publisher, author);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Books.Single(b => b.Id == book.Id);
            tracked.Name = "Новое";
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Books.Single(b => b.Id == book.Id);
            Assert.That(reloaded.Name, Is.EqualTo("Новое"));
        }

        [Test]
        public void Update_AddGenre_Persists()
        {
            var author = new Author("Т", "Л");
            var publisher = new Publisher("Издательство");
            var genre = new Genre("Роман");
            var book = new Book("Книга", 100, isbn: null, 2000, publisher, author);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.Add(genre);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var trackedBook = this.DataContext.Books.Single(b => b.Id == book.Id);
            var trackedGenre = this.DataContext.Genres.Single(g => g.Id == genre.Id);
            _ = trackedBook.AddGenre(trackedGenre);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Books
                .Include(b => b.Genre)
                .Single(b => b.Id == book.Id);

            Assert.That(reloaded.Genre?.Id, Is.EqualTo(genre.Id));
        }

        [Test]
        public void Update_RemoveGenre_Persists()
        {
            var author = new Author("Т", "Л");
            var publisher = new Publisher("Издательство");
            var genre = new Genre("Роман");
            var book = new Book("Книга", 100, isbn: null, 2000, publisher, author);
            _ = book.AddGenre(genre);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var trackedBook = this.DataContext.Books.Single(b => b.Id == book.Id);
            var trackedGenre = this.DataContext.Genres.Single(g => g.Id == genre.Id);
            _ = trackedBook.RemoveGenre(trackedGenre);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Books
                .Include(b => b.Genre)
                .Single(b => b.Id == book.Id);

            Assert.That(reloaded.Genre, Is.Null);
        }

        [Test]
        public void Update_AddShelf_Persists()
        {
            var author = new Author("Т", "Л");
            var publisher = new Publisher("Издательство");
            var shelf = new Shelf("Классика");
            var book = new Book("Книга", 100, isbn: null, 2000, publisher, author);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.Add(shelf);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var trackedBook = this.DataContext.Books.Single(b => b.Id == book.Id);
            var trackedShelf = this.DataContext.Shelves.Single(s => s.Id == shelf.Id);
            _ = trackedBook.AddShelf(trackedShelf);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Books
                .Include(b => b.Shelf)
                .Single(b => b.Id == book.Id);

            Assert.That(reloaded.Shelf?.Id, Is.EqualTo(shelf.Id));
        }

        [Test]
        public void Update_RemoveShelf_Persists()
        {
            var author = new Author("Т", "Л");
            var publisher = new Publisher("Издательство");
            var shelf = new Shelf("Классика");
            var book = new Book("Книга", 100, isbn: null, 2000, publisher, author);
            _ = book.AddShelf(shelf);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var trackedBook = this.DataContext.Books.Single(b => b.Id == book.Id);
            var trackedShelf = this.DataContext.Shelves.Single(s => s.Id == shelf.Id);
            _ = trackedBook.RemoveShelf(trackedShelf);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Books
                .Include(b => b.Shelf)
                .Single(b => b.Id == book.Id);

            Assert.That(reloaded.Shelf, Is.Null);
        }

        [Test]
        public void Delete_Book_RemovedFromDatabase()
        {
            var author = new Author("Т", "Л");
            var publisher = new Publisher("Издательство");
            var book = new Book("Книга", 100, isbn: null, 2000, publisher, author);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Books.Single(b => b.Id == book.Id);
            _ = this.DataContext.Remove(tracked);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            Assert.That(this.DataContext.Books.Any(b => b.Id == book.Id), Is.False);
        }
    }
}
