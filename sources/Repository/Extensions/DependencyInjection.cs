// <copyright file="DependencyInjection.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

namespace Repository.Extensions
{
    using Microsoft.Extensions.DependencyInjection;
    using Repository.Abstraction;

    /// <summary>
    /// Методы расширения для регистрации репозиториев в DI-контейнере.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Регистрирует все репозитории слоя.
        /// </summary>
        /// <param name="services"> Коллекция сервисов. </param>
        /// <returns> Та же коллекция. </returns>
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            ArgumentNullException.ThrowIfNull(services);

            _ = services.AddScoped<IBookRepository, BookRepository>();
            _ = services.AddScoped<IShelfRepository, ShelfRepository>();
            _ = services.AddScoped<IAuthorRepository, AuthorRepository>();
            _ = services.AddScoped<IPublisherRepository, PublisherRepository>();
            _ = services.AddScoped<IGenreRepository, GenreRepository>();

            return services;
        }
    }
}
