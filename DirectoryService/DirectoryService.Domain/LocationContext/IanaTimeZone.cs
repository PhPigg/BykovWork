using System;
using System.Collections.Generic;
using System.Text;

namespace DirectoryService.Domain.LocationContext
{
    public sealed record IanaTimeZone
    {
        public string Value { get; }

        private IanaTimeZone(string value)
        {
            Value = value;
        }

        public static IanaTimeZone Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Часовой пояс не может быть пустым.", nameof(value));

            ValidateIanaTimeZone(value);

            return new IanaTimeZone(value);
        }

        private static void ValidateIanaTimeZone(string timeZoneId)
        {
            // Проверка поддержки часового пояса в текущей системе
            try
            {
                _ = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            }
            catch (TimeZoneNotFoundException)
            {
                throw new ArgumentException(
                    $"Недопустимый или не поддерживаемый IANA-идентификатор часового пояса: '{timeZoneId}'.",
                    nameof(timeZoneId)
                );
            }
        }

        
    }
}
