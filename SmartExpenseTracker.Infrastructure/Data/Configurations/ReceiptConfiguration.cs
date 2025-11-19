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
    public class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.FileName)
                   .IsRequired()
                   .HasMaxLength(255);
            builder.Property(r => r.OriginalFilename)
                  .IsRequired()
                  .HasMaxLength(255);
            builder.Property(r => r.ContentType)
                  .IsRequired()
                  .HasMaxLength(100);
            builder.Property(r => r.BlobUrl)
                 .IsRequired()
                 .HasMaxLength(2048);
            builder.Property(r => r.BlobName)
                 .IsRequired()
                 .HasMaxLength(255);
            builder.Property(r => r.BlobContainer)
                 .IsRequired()
                 .HasMaxLength(100);

            builder.Property(r => r.CreatedBy)
                   .HasMaxLength(255);
            builder.Property(r => r.UpdatedBy)
                   .HasMaxLength(255);
            builder.HasIndex(r => r.TransactionId)
                   .IsUnique();
            // Navigation properties
            builder.HasOne(r => r.Transaction)
                   .WithOne(t => t.Receipt)
                   .HasForeignKey<Receipt>(r => r.TransactionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
