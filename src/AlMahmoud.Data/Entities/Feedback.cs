namespace AlMahmoud.Data.Entities;

/// <summary>إفادة من زائر: ملاحظة خطأ، أو اقتراح، أو إفادة علمية تُضاف للترجمة.</summary>
public class Feedback
{
    public int Id { get; set; }
    public FeedbackType Type { get; set; }

    public string? Name { get; set; }
    public string? Contact { get; set; }

    /// <summary>موضع الملاحظة (للأخطاء): الفصل/العنوان المعني داخل الترجمة.</summary>
    public string? SectionRef { get; set; }

    /// <summary>النص محل الملاحظة كما ورد في الموقع (للأخطاء).</summary>
    public string? Quote { get; set; }

    /// <summary>متن الملاحظة/الاقتراح/الإفادة، أو التصحيح المقترح.</summary>
    public string Content { get; set; } = "";

    public ReviewStatus Status { get; set; }
    public string? AdminNotes { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>حقول إضافية مرنة (JSON). نص في SQLite، jsonb في PostgreSQL.</summary>
    public string? ExtraJson { get; set; }
}
