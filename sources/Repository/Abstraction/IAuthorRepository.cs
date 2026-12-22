// <copyright file="IAuthorRepository.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Abstraction
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Domain;

    /// <summary>
    /// Репозиторий авторов.
    /// </summary>
    public interface IAuthorRepository : IRepository<Author>
    {
        /// <summary>
        /// Поиск авторов по подстроке в имени, фамилии или отчестве.
        /// </summary>
        /// <param name="term"> Поисковый запрос (может быть <see langword="null"/>). </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Найденные авторы. </returns>
        Task<ISet<Author>> SearchAsync(string? term = null, CancellationToken ct = default);

        /// <summary>
        /// Получает авторов книги.
        /// </summary>
        /// <param name="bookId"> Идентификатор книги. </param>
        /// <param name="ct"> Токен отмены. </param>
        /// <returns> Авторы книги. </returns>
        Task<ISet<Author>> GetByBookAsync(Guid bookId, CancellationToken ct = default);
    }
}
