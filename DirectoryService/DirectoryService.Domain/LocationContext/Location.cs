using System;
using System.Collections.Generic;
using System.Text;

namespace DirectoryService.Domain.LocationContext
{
    public class Location
    {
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
        public LocationId Id { get; }
        public LocationName Name { get; }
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
        }
    }
}
