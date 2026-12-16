// <copyright file="Publisher.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Domain
{
    using System;
    using System.Collections.Generic;
    using Domain.Abstractions;

    /// <summary>
    /// Издательство.
    /// </summary>
    public sealed class Publisher : NamedEntity<Publisher>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Publisher"/>.
        /// </summary>
        /// <param name="name"> Название. </param>
        /// <exception cref="ArgumentNullException"> В случае <paramref name="name"/> равным <see langword="null"/>. </exception>
        public Publisher(string name)
            : base(name)
        {
        }

#pragma warning disable S1133 // Do not forget to remove this deprecated code someday.
        [Obsolete("For ORM only")]
        private Publisher()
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
