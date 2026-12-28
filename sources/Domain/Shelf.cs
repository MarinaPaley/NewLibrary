// <copyright file="Shelf.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Domain
{
    using System;
    using System.Collections.Generic;
    using Domain.Abstractions;

    /// <summary>
    /// Полка.
    /// </summary>
    public sealed class Shelf : NamedEntity<Shelf>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Shelf"/>.
        /// </summary>
        /// <param name="name"> Название.</param>
        /// <exception cref="ArgumentNullException"> В случае <paramref name="name"/> равным <see langword="null"/>. </exception>
        public Shelf(string name)
            : base(name)
        {
        }

#pragma warning disable S1133 // Do not forget to remove this deprecated code someday.
        [Obsolete("For ORM only", true)]
        private Shelf()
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
