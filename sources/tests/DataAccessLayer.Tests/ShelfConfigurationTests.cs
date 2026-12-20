// <copyright file="ShelfConfigurationTests.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace DataAccessLayer.Tests
{
    using System.Linq;
    using DataAccessLayer.Tests.Abstraction;
    using Domain;
    using Microsoft.EntityFrameworkCore;
    using NUnit.Framework;

    /// <summary>
    /// Тесты для <see cref="DataAccessLayer.Configurations.ShelfConfiguration"/>.
    /// </summary>
    [TestFixture]
    internal sealed class ShelfConfigurationTests : BaseConfigurationTests
    {
        [Test]
        public void Create_Minimal_Success()
        {
            // arrange
            var shelf = new Shelf("Классика");

            // act
            _ = this.DataContext.Add(shelf);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            // assert
            var result = this.DataContext.Shelves.SingleOrDefault(s => s.Id == shelf.Id);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.Name, Is.EqualTo("Классика"));
            }
        }

        [Test]
        public void Shelf_Name_ConfiguredAsUnique()
        {
            // arrange
            var entityType = this.DataContext.Model.FindEntityType(typeof(Shelf))!;

            // act
            var index = entityType.GetIndexes()
                .SingleOrDefault(i => i.IsUnique
                    && i.Properties.Count == 1
                    && string.Equals(i.Properties[0].Name, nameof(Publisher.Name), StringComparison.OrdinalIgnoreCase));

            // assert
            Assert.That(index, Is.Not.Null, "Name должен иметь уникальный индекс");
        }

        [Test]
        public void Create_WithBooks_NavigateIsLinked()
        {
            // arrange
            var author = new Author("Толстой", "Лев");
            var publisher = new Publisher("Издательство");
            var shelf = new Shelf("Классика");
            var book = new Book("Книга", 100, isbn: null, 2000, publisher, author);
            _ = book.AddShelf(shelf);

            // act
            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var loaded = this.DataContext.Shelves
                .Include(s => s.Books)
                .Single(s => s.Id == shelf.Id);

            // assert
            Assert.That(loaded.Books.Single().Id, Is.EqualTo(book.Id));
        }

        [Test]
        public void Update_Name_Persists()
        {
            // arrange
            var shelf = new Shelf("Старое");
            _ = this.DataContext.Add(shelf);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            // act
            var tracked = this.DataContext.Shelves.Single(s => s.Id == shelf.Id);
            tracked.Name = "Новое";
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            // assert
            var reloaded = this.DataContext.Shelves.Single(s => s.Id == shelf.Id);
            Assert.That(reloaded.Name, Is.EqualTo("Новое"));
        }

        [Test]
        public void Delete_WithoutBooks_RemovedFromDatabase()
        {
            // arrange
            var shelf = new Shelf("Классика");
            _ = this.DataContext.Add(shelf);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            // act
            var tracked = this.DataContext.Shelves.Single(s => s.Id == shelf.Id);
            _ = this.DataContext.Remove(tracked);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            // assert
            Assert.That(this.DataContext.Shelves.Any(s => s.Id == shelf.Id), Is.False);
        }

        [Test]
        public void Shelf_DeleteBehavior_IsNoAction()
        {
            // arrange
            var entityType = this.DataContext.Model.FindEntityType(typeof(Book))!;

            // act
            var foreignKey = entityType.GetForeignKeys()
                .Single(f => f.PrincipalEntityType.ClrType == typeof(Shelf));

            // assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(foreignKey.IsRequired, Is.False);
                Assert.That(foreignKey.DeleteBehavior, Is.EqualTo(DeleteBehavior.NoAction));
            }
        }
    }
}
