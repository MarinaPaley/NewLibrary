// <copyright file="GenreRepositoryTests.cs" company="Филипченко Марина Алексеевна">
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
    /// Тесты для <see cref="Repository.GenreRepository"/>.
    /// </summary>
    [TestFixture]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    internal sealed class GenreRepositoryTests : BaseRepositoryTests
    {
        private GenreRepository repository = null!;

        [SetUp]
        public void SetUp()
        {
            this.repository = new GenreRepository(this.DataContext, NullLogger<GenreRepository>.Instance);
        }

        [Test]
        public async Task GetByNameAsync_Found()
        {
            _ = await this.DataContext.AddAsync(new Genre("Фантастика"));
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.GetByNameAsync("Фантастика");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.Name, Is.EqualTo("Фантастика"));
            }
        }

        [Test]
        public async Task GetByNameAsync_NotFound_ReturnsNull()
        {
            Assert.That(await this.repository.GetByNameAsync("Нет такого"), Is.Null);
        }

        [Test]
        public async Task SearchByNameAsync_PartialMatch()
        {
            _ = await this.DataContext.AddAsync(new Genre("Фантастика"));
            _ = await this.DataContext.AddAsync(new Genre("Научная фантастика"));
            _ = await this.DataContext.AddAsync(new Genre("Классика"));
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.SearchByNameAsync("фантаст");

            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchByNameAsync_Null_ReturnsAll()
        {
            _ = await this.DataContext.AddAsync(new Genre("А"));
            _ = await this.DataContext.AddAsync(new Genre("Б"));
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.SearchByNameAsync();

            Assert.That(result, Has.Count.EqualTo(2));
        }
    }
}
