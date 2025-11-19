using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartExpenseTracker.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpenseTracker.Infrastructure.Data.Configurations
{
    public class CategoryConfiguration :IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(c => c.Type)
                   .HasConversion<int>()
                   .IsRequired();

            builder.Property(c => c.Color)
                .HasMaxLength(7); // e.g., #FFFFFF

            builder.Property(c => c.CreatedBy)
                   .HasMaxLength(255);
            builder.Property(c => c.UpdatedBy)
                   .HasMaxLength(255);
            builder.HasIndex(c => new { c.UserId, c.Name }).IsUnique();
            builder.HasIndex(c => c.UserId);

            // Navigation properties
            builder.HasOne(c => c.User)
                   .WithMany(u => u.Categories)
                   .HasForeignKey(c => c.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(c => c.Transactions)
                   .WithOne(t => t.Category)
                   .HasForeignKey(t => t.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(c => c.Budgets)
                   .WithOne(b => b.Category)
                   .HasForeignKey(b => b.CategoryId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
