using DirectoryService.Domain.LocationContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace DirectoryService.Domain.DepartamentsContext
{
    internal class DepartamentsId
    {
        public Guid Value { get; }

        private DepartamentsId(Guid value)
        {
            Value = value;
        }

        public static DepartamentsId Create(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("Идентификатор не может быть пустым.", nameof(value));

            return new DepartamentsId(value);
        }
    }
}
