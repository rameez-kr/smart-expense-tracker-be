using SmartExpenseTracker.Domain.Common;

namespace SmartExpenseTracker.Domain.Entities
{
    public class Receipt: BaseAuditableEntity
    {
        public string FileName { get; set; } = string.Empty;
        public string OriginalFilename { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string BlobUrl { get; set; } = string.Empty;
        public string BlobContainer { get; set; } = string.Empty;
        public string BlobName { get; set; } = string.Empty;
        public int TransactionId { get; set; }
        public virtual Transaction Transaction { get; set; } = null!;
    }
}
