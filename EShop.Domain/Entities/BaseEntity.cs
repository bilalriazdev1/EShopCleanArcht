using System;
using System.Collections.Generic;
using System.Text;

namespace EShop.Domain.Entities
{
    public class BaseEntity
    {
        public BaseEntity()
        {
            Id = Guid.NewGuid();
            IsActive = true;
            IsDeleted = false;
        }
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}