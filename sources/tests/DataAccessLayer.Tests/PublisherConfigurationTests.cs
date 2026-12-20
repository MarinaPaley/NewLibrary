// <copyright file="PublisherConfigurationTests.cs" company="Филипченко Марина Алексеевна">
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
    /// Тесты для <see cref="DataAccessLayer.Configurations.PublisherConfiguration"/>.
    /// </summary>
    [TestFixture]
    internal sealed class PublisherConfigurationTests : BaseConfigurationTests
    {
        [Test]
        public void Create_Minimal_Success()
        {
            // arrange
            var publisher = new Publisher("Издательство");

            // act
            _ = this.DataContext.Add(publisher);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var result = this.DataContext.Publishers.SingleOrDefault(p => p.Id == publisher.Id);

            // assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.Name, Is.EqualTo("Издательство"));
            }
        }

        [Test]
        public void Create_GeneratesNonEmptyId_Success()
        {
            // arrange
            var publisher = new Publisher("Издательство");

            // act
            _ = this.DataContext.Add(publisher);
            _ = this.DataContext.SaveChanges();

            // assert
            Assert.That(publisher.Id, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void Publisher_Name_ConfiguredAsUnique()
        {
            // arrange
            var entityType = this.DataContext.Model.FindEntityType(typeof(Publisher))!;

            // act
            var index = entityType.GetIndexes()
                .SingleOrDefault(i => i.IsUnique
                    && i.Properties.Count == 1
                    && string.Equals(i.Properties[0].Name, nameof(Publisher.Name), StringComparison.OrdinalIgnoreCase));

            // assert
            Assert.That(index, Is.Not.Null, "Name должен иметь уникальный индекс");
        }

        [Test]
        public void Create_WithBooks_NavIsLinked()
        {
            // arrange
            var author = new Author("Т", "Л");
            var publisher = new Publisher("Издательство");
            var book = new Book("Книга", 100, isbn: null, 2000, publisher, author);

            // act
            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var loaded = this.DataContext.Publishers
                .Include(p => p.Books)
                .Single(p => p.Id == publisher.Id);

            // assert
            Assert.That(loaded.Books.Single().Id, Is.EqualTo(book.Id));
        }

        [Test]
        public void Update_Name_Persists()
        {
            // arrange
            var publisher = new Publisher("Старое");

            // act
            _ = this.DataContext.Add(publisher);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Publishers.Single(p => p.Id == publisher.Id);
            tracked.Name = "Новое";
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Publishers.Single(p => p.Id == publisher.Id);

            // assert
            Assert.That(reloaded.Name, Is.EqualTo("Новое"));
        }

        [Test]
        public void Delete_WithoutBooks_RemovedFromDatabase()
        {
            // arrange
            var publisher = new Publisher("Издательство");

            // act
            _ = this.DataContext.Add(publisher);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Publishers.Single(p => p.Id == publisher.Id);
            _ = this.DataContext.Remove(tracked);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            // assert
            Assert.That(this.DataContext.Publishers.Any(p => p.Id == publisher.Id), Is.False);
        }

        [Test]
        public void Publisher_DeleteBehavior_IsNoAction()
        {
            // arrange
            var entityType = this.DataContext.Model.FindEntityType(typeof(Book))!;

            // act
            var foreignKey = entityType.GetForeignKeys()
                .Single(f => f.PrincipalEntityType.ClrType == typeof(Publisher));

            // assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(foreignKey.IsRequired, Is.True);  // Publisher — обязателен
                Assert.That(foreignKey.DeleteBehavior, Is.EqualTo(DeleteBehavior.NoAction));
            }
        }
    }
}
