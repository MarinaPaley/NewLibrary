// <copyright file="Genre.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Domain
{
    using System;
    using System.Collections.Generic;
    using Domain.Abstractions;

    /// <summary>
    /// Жанр.
    /// </summary>
    public sealed class Genre : NamedEntity<Genre>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Genre"/>.
        /// </summary>
        /// <param name="name"> Название жанра. </param>
        /// <exception cref="ArgumentNullException"> в случае <paramref name="name"/> равным <see langword="null"/>.</exception>
        public Genre(string name)
            : base(name)
        {
        }

#pragma warning disable S1133 // Do not forget to remove this deprecated code someday.
        [Obsolete("For ORM only", true)]
        private Genre()
            : base("Не задано")
        {
        }
#pragma warning restore S1133 // Do not forget to remove this deprecated code someday.

        /// <summary>
        /// Книги.
        /// </summary>
        public ISet<Book> Books { get; private set; } = new HashSet<Book>();
    }
}
