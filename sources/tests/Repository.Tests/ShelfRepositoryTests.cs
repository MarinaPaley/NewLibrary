// <copyright file="ShelfRepositoryTests.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Tests
{
    using System.Threading.Tasks;
    using Domain;
    using Microsoft.Extensions.Logging.Abstractions;
    using NUnit.Framework;
    using Repository.Tests.Abstraction;

    /// <summary>
    /// Тесты для <see cref="Repository.ShelfRepository"/>.
    /// </summary>
    [TestFixture]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    internal sealed class ShelfRepositoryTests : BaseRepositoryTests
    {
        private ShelfRepository repository = null!;

        [SetUp]
        public void SetUp()
        {
            this.repository = new ShelfRepository(this.DataContext, NullLogger<ShelfRepository>.Instance);
        }

        [Test]
        public async Task GetByNameAsync_Found()
        {
            _ = await this.DataContext.AddAsync(new Shelf("Классика"));
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.GetByNameAsync("Классика");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.Name, Is.EqualTo("Классика"));
            }
        }

        [Test]
        public async Task GetByNameAsync_NotFound_ReturnsNull()
        {
            Assert.That(await this.repository.GetByNameAsync("Нет такой"), Is.Null);
        }

        [Test]
        public async Task SearchByNameAsync_PartialMatch()
        {
            _ = await this.DataContext.AddAsync(new Shelf("Классика"));
            _ = await this.DataContext.AddAsync(new Shelf("Классика 19 века"));
            _ = await this.DataContext.AddAsync(new Shelf("Фантастика"));
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.SearchByNameAsync("классик");

            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchByNameAsync_EmptyTerm_ReturnsAll()
        {
            _ = await this.DataContext.AddAsync(new Shelf("А"));
            _ = await this.DataContext.AddAsync(new Shelf("Б"));
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.SearchByNameAsync(string.Empty);

            Assert.That(result, Has.Count.EqualTo(2));
        }
    }
}
