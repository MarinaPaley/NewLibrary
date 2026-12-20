// <copyright file="AuthorConfigurationTests.cs" company="Филипченко Марина Алексеевна">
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
    /// Тесты для <see cref="DataAccessLayer.Configurations.AuthorConfiguration"/>.
    /// </summary>
    [TestFixture]
    internal sealed class AuthorConfigurationTests : BaseConfigurationTests
    {
        [Test]
        public void Create_Minimal_Success()
        {
            // arrange
            var author = new Author("Толстой", "Лев");

            // act
            _ = this.DataContext.Add(author);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var result = this.DataContext.Authors.SingleOrDefault(a => a.Id == author.Id);

            // assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.Name, Is.EqualTo("Лев"));
                Assert.That(result.FamilyName, Is.EqualTo("Толстой"));
                Assert.That(result.Patronymic, Is.Null);
            }
        }

        [Test]
        public void Create_WithAllFields_Success()
        {
            // arrange
            var author = new Author("Толстой", "Лев", "Николаевич")
            {
                DateBirth = new DateOnly(1828, 9, 9),
                DateDeath = new DateOnly(1910, 11, 20),
            };

            // act
            _ = this.DataContext.Add(author);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var result = this.DataContext.Authors.Single(a => a.Id == author.Id);

            // assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Patronymic, Is.EqualTo("Николаевич"));
                Assert.That(result.DateBirth, Is.EqualTo(new DateOnly(1828, 9, 9)));
                Assert.That(result.DateDeath, Is.EqualTo(new DateOnly(1910, 11, 20)));
            }
        }

        [Test]
        public void Create_GeneratesNonEmptyId_Success()
        {
            // arrange
            var author = new Author("Толстой", "Лев");

            // act
            _ = this.DataContext.Add(author);
            _ = this.DataContext.SaveChanges();

            // assert
            Assert.That(author.Id, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void Create_WithBooks_LinkIsPersisted()
        {
            // arrange
            var author = new Author("Толстой", "Лев");
            var publisher = new Publisher("Издательство");
            var book = new Book("Война и мир", 1300, isbn: null, 1869, publisher, author);

            // act
            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var loaded = this.DataContext.Authors
                .Include(a => a.Books)
                .Single(a => a.Id == author.Id);

            // assert
            Assert.That(loaded.Books.Single().Id, Is.EqualTo(book.Id));
        }

        [Test]
        public void Update_Name_Persists()
        {
            // arrange
            var author = new Author("Толстой", "Лев");

            // act
            _ = this.DataContext.Add(author);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Authors.Single(a => a.Id == author.Id);
            tracked.Name = "Алексей";
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Authors.Single(a => a.Id == author.Id);

            // assert
            Assert.That(reloaded.Name, Is.EqualTo("Алексей"));
        }

        [Test]
        public void Update_FamilyName_Persists()
        {
            // arrange
            var author = new Author("Толстой", "Лев");

            // act
            _ = this.DataContext.Add(author);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Authors.Single(a => a.Id == author.Id);
            tracked.FamilyName = "Толстой-Белый";
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Authors.Single(a => a.Id == author.Id);

            // assert
            Assert.That(reloaded.FamilyName, Is.EqualTo("Толстой-Белый"));
        }

        [Test]
        public void Update_Patronymic_FromNullToValue_Persists()
        {
            // arrange
            var author = new Author("Толстой", "Лев");

            // act
            _ = this.DataContext.Add(author);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Authors.Single(a => a.Id == author.Id);
            tracked.Patronymic = "Николаевич";
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Authors.Single(a => a.Id == author.Id);

            // assert
            Assert.That(reloaded.Patronymic, Is.EqualTo("Николаевич"));
        }

        [Test]
        public void Update_Patronymic_FromValueToNull_Persists()
        {
            // arrange
            var author = new Author("Толстой", "Лев", "Николаевич");

            // act
            _ = this.DataContext.Add(author);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Authors.Single(a => a.Id == author.Id);
            tracked.Patronymic = null;
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Authors.Single(a => a.Id == author.Id);

            // assert
            Assert.That(reloaded.Patronymic, Is.Null);
        }

        [Test]
        public void Update_Dates_Persists()
        {
            // arrange
            var author = new Author("Толстой", "Лев");

            // act
            _ = this.DataContext.Add(author);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Authors.Single(a => a.Id == author.Id);
            tracked.DateBirth = new DateOnly(1828, 9, 9);
            tracked.DateDeath = new DateOnly(1910, 11, 20);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var reloaded = this.DataContext.Authors.Single(a => a.Id == author.Id);

            // assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(reloaded.DateBirth, Is.EqualTo(new DateOnly(1828, 9, 9)));
                Assert.That(reloaded.DateDeath, Is.EqualTo(new DateOnly(1910, 11, 20)));
            }
        }

        [Test]
        public void Delete_WithoutBooks_RemovedFromDatabase()
        {
            // arrange
            var author = new Author("Толстой", "Лев");

            // act
            _ = this.DataContext.Add(author);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Authors.Single(a => a.Id == author.Id);
            _ = this.DataContext.Remove(tracked);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            // assert
            Assert.That(this.DataContext.Authors.Any(a => a.Id == author.Id), Is.False);
        }

        [Test]
        public void Delete_WithBooks_JoinRemoved_BookRemains()
        {
            // arrange
            var author = new Author("Толстой", "Лев");

            // act
            var publisher = new Publisher("Издательство");
            var book = new Book("Война и мир", 1300, isbn: null, 1869, publisher, author);

            _ = this.DataContext.Add(book);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            var tracked = this.DataContext.Authors
                .Include(a => a.Books)
                .Single(a => a.Id == author.Id);
            _ = this.DataContext.Remove(tracked);
            _ = this.DataContext.SaveChanges();
            this.DataContext.ChangeTracker.Clear();

            // assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(this.DataContext.Authors.Any(a => a.Id == author.Id), Is.False);
                Assert.That(this.DataContext.Books.Any(b => b.Id == book.Id), Is.True);
            }
        }
    }
}
