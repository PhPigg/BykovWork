using System;
using System.Collections.Generic;
using System.Text;

namespace DirectoryService.Domain.LocationContext
{
    public sealed record EntityLifeTime
    {
        public DateTime CreatedAt { get; }
        public DateTime UpdatedAt { get; }
        public bool IsActive { get; }

        private EntityLifeTime(DateTime createdAT, DateTime updatedAT, bool isActive)
        {
            CreatedAt = createdAT;
            UpdatedAt = updatedAT;
            IsActive = isActive;
        }

        public static EntityLifeTime Create(DateTime createdAT, DateTime updatedAT, bool isActive)
        {
            if (createdAT == DateTime.MinValue || createdAT == DateTime.MaxValue)
                throw new ArgumentException("Некорректное значение даты создания.", nameof(createdAT));

            if (updatedAT == DateTime.MinValue || updatedAT == DateTime.MaxValue)
                throw new ArgumentException(
                    "Некорректное значение даты обновления.",
                    nameof(updatedAT)
                );

            if (updatedAT < createdAT)
                throw new ArgumentException(
                    "Дата обновления не может быть меньше даты создания.",
                    nameof(updatedAT)
                );

            return new EntityLifeTime(createdAT, updatedAT, isActive);
        }

    }
}
