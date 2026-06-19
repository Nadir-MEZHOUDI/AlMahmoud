using System.ComponentModel.DataAnnotations;

namespace AlMahmoud.Web.Features.Students;

public class StudentForm
{
    [Required(ErrorMessage = "الاسم الكامل مطلوب")]
    [StringLength(200, ErrorMessage = "الاسم طويل جدًا")]
    public string FullName { get; set; } = "";

    [StringLength(200, ErrorMessage = "اسم القبيلة طويل جدًا")]
    public string? Tribe { get; set; }

    [StringLength(120, ErrorMessage = "اسم البلد طويل جدًا")]
    public string? Country { get; set; }

    [StringLength(2000, ErrorMessage = "النص طويل جدًا")]
    public string? SubjectsStudied { get; set; }

    [StringLength(200, ErrorMessage = "الفترة طويلة جدًا")]
    public string? Period { get; set; }

    [StringLength(200, ErrorMessage = "وسيلة التواصل طويلة جدًا")]
    public string? Contact { get; set; }

    [StringLength(2000, ErrorMessage = "الملاحظات طويلة جدًا")]
    public string? Notes { get; set; }
}
