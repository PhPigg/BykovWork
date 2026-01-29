using DirectoryService.Domain.Common;
using DirectoryService.Domain.LocationContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace DirectoryService.Domain.DepartamentsContext
{
    internal class Departament
    {
        // конструктор
        public Departament(
        DepartamentsId id,
        DepartamentsIdentifier identifier,
        CorrectName name,
        DepartamentsPath path,
        DepartamentsDepth depth,

    )
        {
            Id = id;
            Address = address;
            Name = name;
            TimeZone = timeZone;
            LifeTime = lifeTime;
        }
        public DepartamentsId Id { get; }
        public CorrectName Name { get; }
        public DepartamentsIdentifier Address { get; }
        public EntityLifeTime LifeTime { get; }
        public IanaTimeZone TimeZone { get; }



        public static Location Create(Guid id, string address, string name,
            string timeZone, DateTime createdAt, DateTime updatedAt)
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

            ValidateIanaTimeZone(timeZone);

            // после всех проверок создаем и возвращаем объект Location
            return new Location(id, address, name, timeZone, createdAt, updatedAt);
        }
}
