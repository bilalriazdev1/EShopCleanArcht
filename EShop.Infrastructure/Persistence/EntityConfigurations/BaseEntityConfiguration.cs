using EShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EShop.Infrastructure.Persistence.EntityConfigurations
{
    public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T>
         where T : BaseEntity
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
                builder.HasKey(e => e.Id);
                builder.Property(e => e.IsActive).IsRequired();
                builder.Property(e => e.IsDeleted).IsRequired();

            ConfigureEntity(builder);
        }

        protected virtual void ConfigureEntity(EntityTypeBuilder<T> builder)
        {

        }
    }
}
