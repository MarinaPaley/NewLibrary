// <copyright file="AuthorRepositoryTests.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Tests
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Domain;
    using Microsoft.Extensions.Logging.Abstractions;
    using NUnit.Framework;
    using Repository.Tests.Abstraction;

    /// <summary>
    /// Тесты для <see cref="Repository.AuthorRepository"/>.
    /// </summary>
    [TestFixture]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    internal sealed class AuthorRepositoryTests : BaseRepositoryTests
    {
        private AuthorRepository repository = null!;

        private Author tolstoy = null!;

        private Author dostoevsky = null!;

        [SetUp]
        public async Task SetUp()
        {
            this.repository = new AuthorRepository(this.DataContext, NullLogger<AuthorRepository>.Instance);

            this.tolstoy = new Author("Толстой", "Лев", "Николаевич");
            this.dostoevsky = new Author("Достоевский", "Фёдор");

            _ = await this.DataContext.AddAsync(this.tolstoy);
            _ = await this.DataContext.AddAsync(this.dostoevsky);
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();
        }

        [Test]
        public async Task SearchAsync_ByName_ReturnsMatches()
        {
            var result = await this.repository.SearchAsync("Лев");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().FamilyName, Is.EqualTo("Толстой"));
            }
        }

        [Test]
        public async Task SearchAsync_ByFamilyName_ReturnsMatches()
        {
            var result = await this.repository.SearchAsync("Достоевский");

            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task SearchAsync_ByPatronymic_ReturnsMatches()
        {
            var result = await this.repository.SearchAsync("Николаевич");

            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task SearchAsync_NullTerm_ReturnsAll()
        {
            var result = await this.repository.SearchAsync();

            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchAsync_CaseInsensitive()
        {
            var result = await this.repository.SearchAsync("толстой");

            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task SearchAsync_NoMatches_ReturnsEmpty()
        {
            var result = await this.repository.SearchAsync("Пушкин");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task SearchAsync_CancelledToken_Throws()
        {
            using var cts = new CancellationTokenSource();
            await cts.CancelAsync();

            await Assert.ThrowsAsync<OperationCanceledException>(
                async () => await this.repository.SearchAsync("Лев", cts.Token).ConfigureAwait(false));
        }

        [Test]
        public async Task GetByBookAsync_ReturnsAuthorsOfBook()
        {
            // Создаём свежего автора с пустым Id — иначе DataContext.Add(book)
            // попытается вставить уже сохранённый this.tolstoy повторно → duplicate key.
            var author = new Author("Толстой", "Лев");
            var publisher = new Publisher("Эксмо");
            var book = CreateBook(publisher, author, "Война и мир");
            this.DataContext.Books.Add(book);
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.GetByBookAsync(book.Id);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().FamilyName, Is.EqualTo("Толстой"));
            }
        }

        [Test]
        public async Task GetByBookAsync_UnknownBook_ReturnsEmpty()
        {
            var result = await this.repository.GetByBookAsync(Guid.NewGuid());

            Assert.That(result, Is.Empty);
        }
    }
}
