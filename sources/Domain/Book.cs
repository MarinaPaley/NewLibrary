// <copyright file="Book.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Domain
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Abstractions;
    using Staff;

    /// <summary>
    /// Книга.
    /// </summary>
    public sealed class Book : NamedEntity<Book>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Book"/>.
        /// </summary>
        /// <param name="name"> Название книги. </param>
        /// <param name="pages"> Количество страниц. </param>
        /// <param name="isbn"> ISBN. </param>
        /// <param name="year"> Год издания.</param>
        /// <param name="publisher"> Издательство. </param>
        /// <param name="authors"> Авторы.</param>
        /// <exception cref="ArgumentNullException"> В случае <paramref name="name"/> равным <see langword="null"/>. </exception>
        public Book(string name, int pages, string? isbn, int year, Publisher publisher, params Author[] authors)
            : base(name)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pages);
            ArgumentNullException.ThrowIfNull(authors);
            if (authors.Length == 0)
            {
                throw new ArgumentException("Коллекция не может быть пустой.", nameof(authors));
            }

            this.Pages = pages;
            this.ISBN = isbn?.TrimOrNull();
            this.Year = year;
            this.Publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
            publisher.Books.Add(this);

            foreach (var author in authors)
            {
                author.AddBook(this);
            }
        }

#pragma warning disable S1133  // Do not forget to remove this deprecated code someday.
#pragma warning disable CS8618 // Non-nullable variable must contain a non-null value when exiting constructor.
        [Obsolete("For ORM only", true)]
        private Book()
            : base("Не задано")
        {
        }
#pragma warning restore CS8618 // Non-nullable variable must contain a non-null value when exiting constructor.
#pragma warning restore S1133 // Do not forget to remove this deprecated code someday.

        /// <summary>
        /// Издательство.
        /// </summary>
        public Publisher Publisher { get; private init; }

        /// <summary>
        /// Авторы.
        /// </summary>
        public ISet<Author> Authors { get; private init; } = new HashSet<Author>();

        /// <summary>
        /// Количество страниц.
        /// </summary>
        public int Pages { get; private init; }

        /// <summary>
        /// ISBN.
        /// </summary>
        public string? ISBN { get; private init; }

        /// <summary>
        /// Год издания.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"> В случае года издания больше текущего.</exception>
        public int Year
        {
            get;
            private init
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
                if (value > DateTime.UtcNow.Year)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        "Год публикации не должен быть больше текущего.");
                }

                field = value;
            }
        }

        /// <summary>
        /// Жанр.
        /// </summary>
        public Genre? Genre { get; private set; }

        /// <summary>
        /// Полка.
        /// </summary>
        public Shelf? Shelf { get; private set; }

        /// <summary>
        /// Добавляет жанр.
        /// </summary>
        /// <param name="genre"> Жанр. </param>
        /// <returns><see langword="true"/>, если добавили, иначе - <see langword="false"/>.</returns>
        public bool AddGenre(Genre genre)
        {
            if (genre is null)
            {
                return false;
            }

            if (ReferenceEquals(this.Genre, genre))
            {
                return false;
            }

            this.Genre?.Books.Remove(this);

            this.Genre = genre;
            genre.Books.Add(this);

            return true;
        }

        /// <summary>
        /// Удаляет жанр у книги.
        /// </summary>
        /// <param name="genre"> Жанр. </param>
        /// <returns> <see langword="true"/>, если удалили, иначе - <see langword="false"/>.</returns>
        public bool RemoveGenre(Genre genre)
        {
            if (genre is null || !ReferenceEquals(this.Genre, genre))
            {
                return false;
            }

            this.Genre = null;
            return genre.Books.Remove(this);
        }

        /// <summary>
        /// Добавляет полку.
        /// </summary>
        /// <param name="shelf"> Полка. </param>
        /// <returns><see langword="true"/>, если добавили, иначе - <see langword="false"/>.</returns>
        public bool AddShelf(Shelf shelf)
        {
            if (shelf is null)
            {
                return false;
            }

            if (ReferenceEquals(this.Shelf, shelf))
            {
                return false;
            }

            this.Shelf?.Books.Remove(this);

            this.Shelf = shelf;
            shelf.Books.Add(this);

            return true;
        }

        /// <summary>
        /// Удаляет полку у книги.
        /// </summary>
        /// <param name="shelf"> Полка. </param>
        /// <returns><see langword="true"/>, если удалили, иначе - <see langword="false"/>.</returns>
        public bool RemoveShelf(Shelf shelf)
        {
            if (shelf is null || !ReferenceEquals(this.Shelf, shelf))
            {
                return false;
            }

            this.Shelf = null;
            return shelf.Books.Remove(this);
        }

        /// <inheritdoc cref="object.ToString()"/>
        public override string ToString()
        {
            return $"{base.ToString()}: [{this.Authors.Join()}]";
        }

        /// <inheritdoc/>
        protected override bool EqualsFields(Book other)
        {
            if (!base.EqualsFields(other))
            {
                return false;
            }

            if (this.ISBN is not null || other.ISBN is not null)
            {
                return string.Equals(this.ISBN, other.ISBN, StringComparison.Ordinal);
            }

            return this.Pages == other.Pages
                && this.Year == other.Year
                && this.Authors.SetEquals(other.Authors)
                && this.Publisher.Equals(other.Publisher);
        }

        /// <inheritdoc/>
        protected override int GetHashCodeFields()
        {
            return this.ISBN is not null
                ? HashCode.Combine(base.GetHashCodeFields(), this.ISBN)
                : HashCode.Combine(
                    base.GetHashCodeFields(),
                    this.Pages,
                    this.Year);
        }
    }
}
