namespace AlMahmoud.Data.Entities;

/// <summary>تسجيل طالب أخذ عن الشيخ أو ينتسب إلى محيطه العلمي.</summary>
public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string? Tribe { get; set; }
    public string? Country { get; set; }
    public string? SubjectsStudied { get; set; }
    public string? Period { get; set; }
    public string? Contact { get; set; }
    public string? Notes { get; set; }

    /// <summary>لا يظهر في الترجمة/القائمة العامة حتى يوافق عليه الشيخ.</summary>
    public ReviewStatus Status { get; set; }
    /// <summary>ملاحظة الشيخ/الإدارة على الطلب (سبب القبول أو الرفض).</summary>
    public string? ReviewNote { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>حقول إضافية مرنة (JSON). تُخزَّن نصًا في SQLite وكـ jsonb في PostgreSQL.</summary>
    public string? ExtraJson { get; set; }
}
