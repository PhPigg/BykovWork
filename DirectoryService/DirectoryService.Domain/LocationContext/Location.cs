using DirectoryService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DirectoryService.Domain.LocationContext
{
    public class Location
    {
        private Guid id;
        private string address;
        private string name;
        private string timezone;
        private DateTime createdAt;
        private DateTime updatedAt;

        // конструктор
        public Location(
        LocationId id,
        LocationAddress address,
        CorrectName name,
        IanaTimeZone timeZone,
        EntityLifeTime lifeTime
    )
       
        {
            Id = id;
            Address = address;
            Name = name;
            TimeZone = timeZone;
            LifeTime = lifeTime;
        }

        public Location(Guid id, string address, string name, string timezone, DateTime createdAt, DateTime updatedAt)
        {
            this.id = id;
            this.address = address;
            this.name = name;
            this.timezone = timezone;
            this.createdAt = createdAt;
            this.updatedAt = updatedAt;
        }

        public LocationId Id { get; }
        public CorrectName Name { get; }
        public LocationAddress Address { get; }
        public EntityLifeTime LifeTime { get; }
        public IanaTimeZone TimeZone { get; }


        
        
        public static Location Create(Guid id, string address, string name,
            string timezone, DateTime createdAt, DateTime updatedAt)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Идентификатор не может быть пустым.", nameof(id));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название локации не может быть пустым.", nameof(name));

            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Адрес локации не может быть пустым.", nameof(address));

            if (createdAt == DateTime.MinValue || createdAt == DateTime.MaxValue)
                throw new ArgumentException("Некорректное значение даты создания.", nameof(createdAt));

            if (updatedAt == DateTime.MinValue || updatedAt == DateTime.MaxValue)
                throw new ArgumentException(
                    "Некорректное значение даты обновления.",
                    nameof(updatedAt)
                );

            ValidateIanaTimeZone(timezone);

            // после всех проверок создаем и возвращаем объект Location
            return new Location(id, address, name, timezone, createdAt, updatedAt);
<<<<<<< HEAD
=======
        }

        private static void ValidateIanaTimeZone(string timeZoneId)
        {
            const int MaxL = 150;
            if (string.IsNullOrWhiteSpace(timeZoneId))
                throw new ArgumentException("Часовой пояс не может быть пустым.", nameof(timeZoneId));

            if (timeZoneId.Length > MaxL)
                throw new ArgumentException(
                    $"Название локации не может превышать ({MaxL} символов.",
                    nameof(timezone)
                );

            // Должен содержать ровно один '/'
            var parts = timeZoneId.Split('/');
            if (parts.Length != 2)
                throw new ArgumentException("Часовой пояс должен быть в формате 'Континент/Город' (например, 'Europe/Moscow').", nameof(timeZoneId));

            var continent = parts[0].Trim();
            var city = parts[1].Trim();

            if (string.IsNullOrWhiteSpace(continent) || string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("Части часового пояса до и после '/' не могут быть пустыми.", nameof(timeZoneId));

            

            // Опционально: разрешить только буквы, подчёркивания и цифры (стандарт IANA)
            if (!IsValidIanaPart(continent) || !IsValidIanaPart(city))
                throw new ArgumentException("Недопустимые символы в идентификаторе часового пояса. Используйте только буквы, цифры и подчёркивания.", nameof(timeZoneId));
        }

        private static bool IsValidIanaPart(string part)
        {
            // IANA timezone components состоят из букв, цифр, подчёркиваний и иногда дефисов,
            // но не начинаются с цифры и не содержат пробелов или слэшей.
            return !string.IsNullOrEmpty(part) &&
                   part.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-');
>>>>>>> f19e3f9 (Metod Validate)
        }
    }
}
