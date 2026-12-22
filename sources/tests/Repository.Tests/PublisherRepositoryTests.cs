// <copyright file="PublisherRepositoryTests.cs" company="Филипченко Марина Алексеевна">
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
    /// Тесты для <see cref="Repository.PublisherRepository"/>.
    /// </summary>
    [TestFixture]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    internal sealed class PublisherRepositoryTests : BaseRepositoryTests
    {
        private PublisherRepository repository = null!;

        [SetUp]
        public void SetUp()
        {
            this.repository = new PublisherRepository(this.DataContext, NullLogger<PublisherRepository>.Instance);
        }

        [Test]
        public async Task GetByNameAsync_Found()
        {
            _ = await this.DataContext.AddAsync(new Publisher("Эксмо"));
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.GetByNameAsync("Эксмо");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.Name, Is.EqualTo("Эксмо"));
            }
        }

        [Test]
        public async Task GetByNameAsync_NotFound_ReturnsNull()
        {
            Assert.That(await this.repository.GetByNameAsync("Не существует"), Is.Null);
        }

        [Test]
        public async Task GetByNameAsync_Whitespace_ReturnsNull()
        {
            Assert.That(await this.repository.GetByNameAsync("   "), Is.Null);
        }

        [Test]
        public async Task SearchByNameAsync_PartialMatch()
        {
            _ = await this.DataContext.AddAsync(new Publisher("Эксмо"));
            _ = await this.DataContext.AddAsync(new Publisher("Эксмо-Пресс"));
            _ = await this.DataContext.AddAsync(new Publisher("АСТ"));
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.SearchByNameAsync("эксмо");

            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task SearchByNameAsync_Null_ReturnsAll()
        {
            _ = await this.DataContext.AddAsync(new Publisher("А"));
            _ = await this.DataContext.AddAsync(new Publisher("Б"));
            _ = await this.DataContext.SaveChangesAsync();
            this.ClearTracker();

            var result = await this.repository.SearchByNameAsync();

            Assert.That(result, Has.Count.EqualTo(2));
        }
    }
}
