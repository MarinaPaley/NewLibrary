// <copyright file="BookRepositoryTests.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Tests
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging.Abstractions;
    using NUnit.Framework;
    using Repository.Tests.Abstraction;

    /// <summary>
    /// Тесты для <see cref="Repository.BookRepository"/>.
    /// </summary>
    [TestFixture]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    internal sealed class BookRepositoryTests : BaseRepositoryTests
    {
        private BookRepository repository = null!;

        private Author author1 = null!;

        private Author author2 = null!;

        private Publisher publisher1 = null!;

        private Publisher publisher2 = null!;

        private Genre fantasy = null!;

        private Genre classic = null!;

        private Shelf shelf = null!;

        [SetUp]
        public async Task SetUp()
        {
            this.repository = new BookRepository(this.DataContext, NullLogger<BookRepository>.Instance);

            this.author1 = new Author("Толстой", "Лев");
            this.author2 = new Author("Достоевский", "Фёдор");
            this.publisher1 = new Publisher("Эксмо");
            this.publisher2 = new Publisher("АСТ");
            this.fantasy = new Genre("Фантастика");
            this.classic = new Genre("Классика");
            this.shelf = new Shelf("Полка А");

            var books = new[]
            {
                CreateBook(this.publisher1, this.author1, "Война и мир", "978-5-17-090212-4", this.classic, this.shelf),
                CreateBook(this.publisher2, this.author2, "Преступление и наказание", "978-5-04-095123-5", this.classic),
                CreateBook(this.publisher1, this.author2, "Идиот", isbn: "978-5-17-090213-1", genre: this.fantasy),
            };

            this.DataContext.Books.AddRange(books);
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();
        }

        [Test]
        public async Task SearchAsync_OnlyTitle_ReturnsMatches()
        {
            var result = await this.repository.SearchAsync(title: "Война");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchAsync_OnlyAuthor_ByFamilyName_ReturnsMatches()
        {
            var result = await this.repository.SearchAsync(author: "Достоевский");

            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchAsync_OnlyAuthor_ByName_ReturnsMatches()
        {
            var result = await this.repository.SearchAsync(author: "лев");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchAsync_OnlyPublisher_ReturnsMatches()
        {
            var result = await this.repository.SearchAsync(publisher: "Эксмо");

            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchAsync_OnlyGenre_ReturnsMatches()
        {
            var result = await this.repository.SearchAsync(genre: "Фантастика");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Идиот"));
            }
        }

        [Test]
        public async Task SearchAsync_OnlyIsbn_ExactMatch()
        {
            var result = await this.repository.SearchAsync(isbn: "978-5-17-090212-4");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchAsync_Combined_ReturnsMatches()
        {
            var result = await this.repository.SearchAsync(
                author: "Достоевский",
                publisher: "АСТ");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Преступление и наказание"));
            }
        }

        [Test]
        public async Task SearchAsync_NoFilters_ReturnsAll()
        {
            var result = await this.repository.SearchAsync();

            Assert.That(result, Has.Count.EqualTo(3));
        }

        [Test]
        public async Task SearchAsync_NoMatches_ReturnsEmpty()
        {
            var result = await this.repository.SearchAsync(title: "Несуществующая");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task SearchAsync_CaseInsensitive()
        {
            var result = await this.repository.SearchAsync(title: "ВОЙНА");

            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task SearchAsync_CancelledToken_Throws()
        {
            using var cts = new CancellationTokenSource();
            await cts.CancelAsync();

            await Assert.ThrowsAsync<OperationCanceledException>(
                async () => await this.repository.SearchAsync(title: "Война", ct: cts.Token).ConfigureAwait(false));
        }

        [Test]
        public async Task GetByShelfAsync_ReturnsOnlyBooksOnShelf()
        {
            var result = await this.repository.GetByShelfAsync(this.shelf.Id);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task GetByShelfAsync_EmptyShelf_ReturnsEmpty()
        {
            var emptyShelf = new Shelf("Пустая");
            _ = await this.DataContext.AddAsync(emptyShelf);
            _ = await this.DataContext.SaveChangesAsync();

            var result = await this.repository.GetByShelfAsync(emptyShelf.Id);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetByShelfNameAsync_ReturnsBooksOnShelf()
        {
            var result = await this.repository.GetByShelfNameAsync("Полка А");

            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task GetByShelfNameAsync_CaseInsensitive()
        {
            var result = await this.repository.GetByShelfNameAsync("полка а");

            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task GetWithoutShelfAsync_ReturnsOnlyBooksWithoutShelf()
        {
            var result = await this.repository.GetWithoutShelfAsync();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(2));
                Assert.That(result.Select(b => b.Name), Does.Not.Contain("Война и мир"));
                Assert.That(result.All(b => b.Shelf == null), Is.True);
            }
        }

        [Test]
        public async Task GetWithoutShelfAsync_AllOnShelves_ReturnsEmpty()
        {
            var shelf2 = new Shelf("Полка Б");
            this.DataContext.Shelves.Add(shelf2);
            _ = await this.DataContext.SaveChangesAsync();

            var booksWithoutShelf = await this.DataContext.Books
                .Where(b => b.Shelf == null)
                .ToListAsync();

            foreach (var book in booksWithoutShelf)
            {
                _ = book.AddShelf(shelf2);
            }

            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.GetWithoutShelfAsync();

            Assert.That(result, Is.Empty);
        }
    }
}
