namespace AlMahmoud.Data.Entities;

/// <summary>رسالة من زائر الموقع.</summary>
public class Message
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Email { get; set; }
    public string? Subject { get; set; }
    public string Body { get; set; } = "";
    public bool IsRead { get; set; }
    /// <summary>سبب تصنيفها مزعجة؛ وهي فارغة للرسائل العادية.</summary>
    public string? SpamReason { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>حقول إضافية مرنة (JSON). تُخزَّن كـ jsonb في PostgreSQL.</summary>
    public string? ExtraJson { get; set; }
}
