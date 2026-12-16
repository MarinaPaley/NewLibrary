// <copyright file="ShelfTests.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Domain.Tests
{
    using System;
    using System.Collections.Generic;
    using Domain;
    using NUnit.Framework;

    [TestFixture]
    public sealed class ShelfTests
    {
        [TestCaseSource(nameof(InvalidNameCases))]
        public void Constructor_InvalidName_Throws(string? name)
        {
            // act & assert
            Assert.Throws<ArgumentException>(() => new Shelf(name!));
        }

        [Test]
        public void Constructor_Valid_InitializesFields()
        {
            // arrange & act
            var shelf = new Shelf("Shelf1");

            // assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(shelf.Name, Is.EqualTo("Shelf1"));
                Assert.That(shelf.Books, Is.Not.Null);
                Assert.That(shelf.Books, Is.Empty);
            }
        }

        private static IEnumerable<TestCaseData> InvalidNameCases()
        {
            yield return new TestCaseData((string?)null).SetArgDisplayNames("Null");
            yield return new TestCaseData(string.Empty).SetArgDisplayNames("Empty");
            yield return new TestCaseData("   ").SetArgDisplayNames("Whitespace");
        }
    }
}
