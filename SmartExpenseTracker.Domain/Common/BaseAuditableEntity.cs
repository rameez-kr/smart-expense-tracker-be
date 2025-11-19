namespace SmartExpenseTracker.Domain.Common
{
    public class BaseAuditableEntity : BaseEntity
    {
        public string CreatedBy { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
    }
}
