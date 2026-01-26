using DirectoryService.Domain.LocationContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace DirectoryService.Domain.Common
{
    public class CorrectName
    {
        // дополнительные константы для валидации
        public const int MaxLength = 128;
        public const int MinLength = 3;

        public string Value { get; } // иммутабельное свойство

        // закрытый конструктор
        private CorrectName(string value)
        {
            Value = value;
        }

        // фабричный метод для создания экземпляра с валидацией
        public static CorrectName Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название локации не может быть пустым.", nameof(value));

            if (value.Length > MaxLength)
                throw new ArgumentException(
                    $"Название локации не может превышать ({MaxLength} символов.",
                    nameof(value)
                );

            if (value.Length < MinLength)
                throw new ArgumentException(
                    $"Название локации должно быть от {MinLength} до {MaxLength} символов.",
                    nameof(value)
                );

            return new CorrectName(value);
        }
    }
}
