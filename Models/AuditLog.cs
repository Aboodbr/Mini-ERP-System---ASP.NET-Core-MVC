namespace Mini_Erp_Usnig_asp.net.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        // معرف المستخدم الذي قام بالحركة (استخدمنا string لأن Identity تستخدم نصوص للمعرفات)
        public string UserId { get; set; }

        public string TableName { get; set; } // اسم الجدول (مثال: Products)
        public string ActionType { get; set; } // نوع الحركة: Create, Update, Delete
        public DateTime DateTime { get; set; } = DateTime.Now; // وقت الحركة

        public string PrimaryKey { get; set; } // رقم العنصر المتأثر (مثال: {"Id": 5})

        // سنحفظ القيم القديمة والجديدة على شكل نص (JSON) لسهولة التخزين
        public string OldValues { get; set; }
        public string NewValues { get; set; }
        public string AffectedColumns { get; set; } // الأعمدة التي تم تعديلها فقط
    }
}