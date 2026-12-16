// <copyright file="IEntity{TEntity}.cs" company="Филипченко Марина Алексеевна">
// Copyright (c) Филипченко Марина Алексеевна 2026. Library.
// </copyright>

#pragma warning disable MA0206 // Remove unnecessary braces in type declaration

namespace Domain.Abstractions
{
    /// <summary>
    /// <c>Curiously Recurring Template Pattern (CRTP)</c>
    /// (<see href="https://en.wikipedia.org/wiki/Curiously_recurring_template_pattern"/>).
    /// <para>
    /// Интерфейс «знает», какой конкретный тип его реализует.
    /// <typeparamref name="TEntity"/> — это конкретный тип-реализация,
    /// который передаёт сам себя в качестве параметра типа.
    /// </para>
    /// </summary>
    /// <typeparam name="TEntity">Конкретный тип, реализующий интерфейс.</typeparam>
    public interface IEntity<TEntity> : IEntity
        where TEntity : class, IEntity<TEntity>
    {
    }
}

#pragma warning restore MA0206 // Remove unnecessary braces in type declaration
