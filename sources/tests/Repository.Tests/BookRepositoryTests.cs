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
            // Arrange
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
            // Act
            var result = await this.repository.SearchAsync(title: "Война");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchAsync_OnlyAuthor_ByFamilyName_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchAsync(author: "Достоевский");

            // Assert
            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchAsync_OnlyAuthor_ByName_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchAsync(author: "лев");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchAsync_OnlyPublisher_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchAsync(publisher: "Эксмо");

            // Assert
            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchAsync_OnlyGenre_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchAsync(genre: "Фантастика");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Идиот"));
            }
        }

        [Test]
        public async Task SearchAsync_OnlyIsbn_ExactMatch()
        {
            // Act
            var result = await this.repository.SearchAsync(isbn: "978-5-17-090212-4");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchAsync_Combined_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchAsync(
                author: "Достоевский",
                publisher: "АСТ");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Преступление и наказание"));
            }
        }

        [Test]
        public async Task SearchAsync_NoFilters_ReturnsAll()
        {
            // Act
            var result = await this.repository.SearchAsync();

            // Assert
            Assert.That(result, Has.Count.EqualTo(3));
        }

        [Test]
        public async Task SearchAsync_NoMatches_ReturnsEmpty()
        {
            // Act
            var result = await this.repository.SearchAsync(title: "Несуществующая");

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task SearchAsync_CaseInsensitive()
        {
            // Act
            var result = await this.repository.SearchAsync(title: "ВОЙНА");

            // Assert
            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task SearchAsync_CancelledToken_Throws()
        {
            // Arrange
            using var cts = new CancellationTokenSource();
            await cts.CancelAsync();

            // Act & Assert
            await Assert.ThrowsAsync<OperationCanceledException>(
                async () => await this.repository.SearchAsync(title: "Война", ct: cts.Token).ConfigureAwait(false));
        }

        [Test]
        public async Task GetByShelfAsync_ReturnsOnlyBooksOnShelf()
        {
            // Act
            var result = await this.repository.GetByShelfAsync(this.shelf.Id);

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task GetByShelfAsync_EmptyShelf_ReturnsEmpty()
        {
            // Arrange
            var emptyShelf = new Shelf("Пустая");
            _ = await this.DataContext.AddAsync(emptyShelf);
            _ = await this.DataContext.SaveChangesAsync();

            // Act
            var result = await this.repository.GetByShelfAsync(emptyShelf.Id);

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetByShelfNameAsync_ReturnsBooksOnShelf()
        {
            // Act
            var result = await this.repository.GetByShelfNameAsync("Полка А");

            // Assert
            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task GetByShelfNameAsync_CaseInsensitive()
        {
            // Act
            var result = await this.repository.GetByShelfNameAsync("полка а");

            // Assert
            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task GetWithoutShelfAsync_ReturnsOnlyBooksWithoutShelf()
        {
            // Act
            var result = await this.repository.GetWithoutShelfAsync();

            // Assert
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
            // Arrange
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

            // Act
            var result = await this.repository.GetWithoutShelfAsync();

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task SearchByTitleAsync_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByTitleAsync("Война");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchByTitleAsync_CaseInsensitive()
        {
            // Act
            var result = await this.repository.SearchByTitleAsync("ВОЙНА");

            // Assert
            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task SearchByTitleAsync_NoMatches_ReturnsEmpty()
        {
            // Act
            var result = await this.repository.SearchByTitleAsync("Несуществующая");

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task SearchByAuthorAsync_ByFamilyName_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByAuthorAsync("Достоевский");

            // Assert
            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchByAuthorAsync_ByName_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByAuthorAsync("лев");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchByAuthorAsync_ByPatronymic_ReturnsMatches()
        {
            // Arrange
            var author = new Author("Пушкин", "Александр", "Сергеевич");
            var publisher = new Publisher("Пушкин-Пресс");
            var genre = new Genre("Поэма");
            var book = CreateBook(
                publisher,
                author,
                "Евгений Онегин",
                isbn: "978-5-17-000000-1",
                genre: genre);
            this.DataContext.Books.Add(book);
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            // Act
            var result = await this.repository.SearchByAuthorAsync("Сергеевич");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Евгений Онегин"));
            }
        }

        [Test]
        public async Task SearchByPublisherAsync_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByPublisherAsync("Эксмо");

            // Assert
            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchByPublisherAsync_CaseInsensitive()
        {
            // Act
            var result = await this.repository.SearchByPublisherAsync("эксмо");

            // Assert
            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchByGenreAsync_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByGenreAsync("Фантастика");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Идиот"));
            }
        }

        [Test]
        public async Task SearchByGenreAsync_NoMatches_ReturnsEmpty()
        {
            // Act
            var result = await this.repository.SearchByGenreAsync("НесуществующийЖанр");

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetByIsbnAsync_ExactMatch()
        {
            // Act
            var result = await this.repository.GetByIsbnAsync("978-5-17-090212-4");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task GetByIsbnAsync_NoMatch_ReturnsEmpty()
        {
            // Act
            var result = await this.repository.GetByIsbnAsync("978-0-00-000000-0");

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetByIsbnAsync_WithSurroundingSpaces_Trimmed()
        {
            // Act
            var result = await this.repository.GetByIsbnAsync("  978-5-17-090212-4  ");

            // Assert
            Assert.That(result, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task SearchByTitleAndGenreAsync_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByTitleAndGenreAsync("Война", "Классика");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchByTitleAndGenreAsync_ConflictingFilters_ReturnsEmpty()
        {
            // Act
            var result = await this.repository.SearchByTitleAndGenreAsync("Война", "Фантастика");

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task SearchByTitleAndPublisherAsync_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByTitleAndPublisherAsync("Война", "Эксмо");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchByTitleAndShelfAsync_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByTitleAndShelfAsync("Война", "Полка А");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchByTitleAndShelfAsync_BookWithoutShelf_Excluded()
        {
            // Act
            var result = await this.repository.SearchByTitleAndShelfAsync("Идиот", "Полка А");

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task SearchByTitleAndAuthorAsync_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByTitleAndAuthorAsync("Война", "Толстой");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Война и мир"));
            }
        }

        [Test]
        public async Task SearchByAuthorAndGenreAsync_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByAuthorAndGenreAsync("Достоевский", "Фантастика");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Идиот"));
            }
        }

        [Test]
        public async Task SearchByAuthorAndPublisherAsync_ReturnsMatches()
        {
            // Act
            var result = await this.repository.SearchByAuthorAndPublisherAsync("Достоевский", "АСТ");

            // Assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Преступление и наказание"));
            }
        }
    }
}
