using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartExpenseTracker.Domain.Entities;
using SmartExpenseTracker.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpenseTracker.Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(u => u.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(512);

            builder.Property(u => u.Role)
                .HasConversion<int>()
                .HasDefaultValue(UserRole.User);

            builder.Property(u => u.CreatedBy)
                .HasMaxLength(255);

            builder.Property(u => u.UpdatedBy)
                .HasMaxLength(255);

            builder.HasIndex(u => u.Email)
                   .IsUnique();

            //Navigation properties
             builder.HasMany(u => u.Categories)
                   .WithOne(c => c.User)
                   .HasForeignKey(c => c.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.Transactions)
                   .WithOne(t => t.User)
                   .HasForeignKey(t => t.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.Budgets)
                     .WithOne(b => b.User)
                     .HasForeignKey(b => b.UserId);
        }
    }
}
