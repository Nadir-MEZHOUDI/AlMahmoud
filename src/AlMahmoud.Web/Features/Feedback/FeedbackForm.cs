using System.ComponentModel.DataAnnotations;
using AlMahmoud.Data.Entities;

namespace AlMahmoud.Web.Features.Feedback;

public class FeedbackForm
{
    public FeedbackType Type { get; set; }

    [StringLength(200, ErrorMessage = "الاسم طويل جدًا")]
    public string? Name { get; set; }

    [StringLength(200, ErrorMessage = "وسيلة التواصل طويلة جدًا")]
    public string? Contact { get; set; }

    [StringLength(200, ErrorMessage = "موضع الخطأ طويل جدًا")]
    public string? SectionRef { get; set; }

    [StringLength(2000, ErrorMessage = "النص المقتبس طويل جدًا")]
    public string? Quote { get; set; }

    [Required(ErrorMessage = "المحتوى مطلوب")]
    [StringLength(4000, ErrorMessage = "المحتوى طويل جدًا")]
    public string Content { get; set; } = "";
}
