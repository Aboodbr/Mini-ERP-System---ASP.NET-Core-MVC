using Microsoft.EntityFrameworkCore.ChangeTracking;
using Mini_Erp_Usnig_asp.net.Models;
using System.Collections.Generic;
using System.Text.Json;

namespace Mini_Erp_Usnig_asp.net.Models
{
    public class AuditEntry
    {
        public EntityEntry Entry { get; }
        public string UserId { get; set; }
        public string TableName { get; set; }
        public string ActionType { get; set; }
        public Dictionary<string, object> KeyValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> OldValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> NewValues { get; } = new Dictionary<string, object>();
        public List<string> ChangedColumns { get; } = new List<string>();
        public List<PropertyEntry> TemporaryProperties { get; } = new List<PropertyEntry>();

        public bool HasTemporaryProperties => TemporaryProperties.Count > 0;

        public AuditEntry(EntityEntry entry)
        {
            Entry = entry;
        }

        public AuditLog ToAuditLog()
        {
            return new AuditLog
            {
                UserId = UserId,
                TableName = TableName,
                ActionType = ActionType,
                DateTime = System.DateTime.Now,
                PrimaryKey = JsonSerializer.Serialize(KeyValues),
                OldValues = OldValues.Count == 0 ? "{}" : JsonSerializer.Serialize(OldValues),
                NewValues = NewValues.Count == 0 ? "{}" : JsonSerializer.Serialize(NewValues),
                AffectedColumns = ChangedColumns.Count == 0 ? "[]" : JsonSerializer.Serialize(ChangedColumns)
            };
        }
    }
}