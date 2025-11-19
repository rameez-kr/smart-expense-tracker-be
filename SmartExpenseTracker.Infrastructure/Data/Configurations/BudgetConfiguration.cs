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
    public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
    {
        public void Configure(EntityTypeBuilder<Budget> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Month)
                   .IsRequired()
                   .HasMaxLength(6);//YYYMM format

            builder.Property(b => b.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(b => b.CreatedBy)
                   .HasMaxLength(255);
            builder.Property(b => b.UpdatedBy)
                   .HasMaxLength(255);

            builder.HasIndex(b => new { b.UserId, b.Month, b.CategoryId }).IsUnique();
            builder.HasIndex(b => b.UserId);
            builder.HasIndex(b => b.Month);

            // Navigation properties
            builder.HasOne(b => b.User)
                   .WithMany(u => u.Budgets)
                   .HasForeignKey(b => b.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Category)
                   .WithMany(c=>c.Budgets)
                   .HasForeignKey(b=>b.CategoryId)
                   .OnDelete(DeleteBehavior.SetNull);

        }
    }
}
