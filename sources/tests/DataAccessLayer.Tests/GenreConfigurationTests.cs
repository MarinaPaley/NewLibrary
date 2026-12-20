// <copyright file="GenreConfigurationTests.cs" company="Филипченко Марина Алексеевна">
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
    /// Тесты для <see cref="DataAccessLayer.Configurations.GenreConfiguration"/>.
    /// </summary>
    [TestFixture]
    internal sealed class GenreConfigurationTests : BaseConfigurationTests
    {
        [Test]
        public void Create_Minimal_Success()
        {
            var genre = new Genre("Роман");

            _ = this.DataContext.Add(genre);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var result = this.DataContext.Genres.SingleOrDefault(g => g.Id == genre.Id);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Роман"));
        }

        [Test]
        public void Genre_Name_ConfiguredAsUnique()
        {
            var entityType = this.DataContext.Model.FindEntityType(typeof(Genre))!;
            var index = entityType.GetIndexes()
                .SingleOrDefault(i => i.IsUnique
                    && i.Properties.Count == 1
                    && string.Equals(i.Properties[0].Name, nameof(Publisher.Name), StringComparison.OrdinalIgnoreCase));

            Assert.That(index, Is.Not.Null, "Name должен иметь уникальный индекс");
        }

        [Test]
        public void Create_WithBooks_NavIsLinked()
        {
            var author = new Author("Т", "Л");
            var publisher = new Publisher("Издательство");
            var genre = new Genre("Роман");
            var book = new Book("Книга", 100, isbn: null, 2000, publisher, author);
            _ = book.AddGenre(genre);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var loaded = this.DataContext.Genres
                .Include(g => g.Books)
                .Single(g => g.Id == genre.Id);

            Assert.That(loaded.Books.Single().Id, Is.EqualTo(book.Id));
        }

        [Test]
        public void Update_Name_Persists()
        {
            var genre = new Genre("Старое");
            _ = this.DataContext.Add(genre);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Genres.Single(g => g.Id == genre.Id);
            tracked.Name = "Новое";
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Genres.Single(g => g.Id == genre.Id);
            Assert.That(reloaded.Name, Is.EqualTo("Новое"));
        }

        [Test]
        public void Delete_WithoutBooks_RemovedFromDatabase()
        {
            var genre = new Genre("Роман");
            _ = this.DataContext.Add(genre);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Genres.Single(g => g.Id == genre.Id);
            _ = this.DataContext.Remove(tracked);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            Assert.That(this.DataContext.Genres.Any(g => g.Id == genre.Id), Is.False);
        }

        [Test]
        public void Genre_DeleteBehavior_IsNoAction()
        {
            // BookConfiguration: HasOne(Genre).IsRequired(false).OnDelete(DeleteBehavior.NoAction).
            var entityType = this.DataContext.Model.FindEntityType(typeof(Book))!;
            var fk = entityType.GetForeignKeys()
                .Single(f => f.PrincipalEntityType.ClrType == typeof(Genre));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(fk.IsRequired, Is.False);
                Assert.That(fk.DeleteBehavior, Is.EqualTo(DeleteBehavior.NoAction));
            }
        }
    }
}
