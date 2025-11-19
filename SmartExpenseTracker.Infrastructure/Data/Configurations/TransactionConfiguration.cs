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
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(t => t.TransactionDate)
                     .IsRequired();

            builder.Property(t => t.Note)
                  .HasMaxLength(1000);

            builder.Property(t => t.Type)
                   .HasConversion<int>()
                   .IsRequired();

            builder.Property(t => t.CreatedBy)
                   .HasMaxLength(255);
            builder.Property(t => t.UpdatedBy)
                     .HasMaxLength(255);

            builder.HasIndex(t => t.UserId);
            builder.HasIndex(t => t.CategoryId);
            builder.HasIndex(t => t.TransactionDate);
            builder.HasIndex(t => new { t.UserId, t.TransactionDate });

            // Navigation properties
            builder.HasOne(t => t.User)
                .WithMany(u=>u.Transactions)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.Category)
                .WithMany(c=>c.Transactions)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Receipt)
                .WithOne(r => r.Transaction)
                .HasForeignKey<Receipt>(r => r.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
