namespace Mini_Erp_Usnig_asp.net.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        // Captures the identity of the user who initiated the action.
        public string UserId { get; set; }

        public string TableName { get; set; } // The name of the database table affected.
        public string ActionType { get; set; } // The type of database operation (Create, Update, or Delete).
        public DateTime DateTime { get; set; } = DateTime.Now; // The timestamp when the operation occurred.

        public string PrimaryKey { get; set; } // The primary key of the affected entity.

        // Store previous and current entity values as JSON to preserve a complete history of changes while keeping the audit schema flexible.
        public string OldValues { get; set; }
        public string NewValues { get; set; }
        public string AffectedColumns { get; set; } // Identifies the specific columns modified during an update operation.
    }
}