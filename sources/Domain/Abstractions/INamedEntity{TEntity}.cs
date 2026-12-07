// <copyright file="INamedEntity{TEntity}.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

#pragma warning disable MA0206 // Remove unnecessary braces in type declaration

namespace Domain.Abstractions
{
    /// <summary>
    /// Шаблонизированный интерфейс именованной сущности.
    /// </summary>
    /// <typeparam name="TEntity"> Конкретный тип именованной сущности. </typeparam>
    public interface INamedEntity<TEntity> : INamedEntity
        where TEntity : class, INamedEntity<TEntity>
    {
    }
}

#pragma warning restore MA0206 // Remove unnecessary braces in type declaration
