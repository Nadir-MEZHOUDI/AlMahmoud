using System.ComponentModel.DataAnnotations;

namespace AlMahmoud.Web.Features.Contact;

public class ContactForm
{
    [Required(ErrorMessage = "الاسم مطلوب")]
    [StringLength(200, ErrorMessage = "الاسم طويل جدًا")]
    public string Name { get; set; } = "";

    [EmailAddress(ErrorMessage = "بريد غير صالح")]
    [StringLength(200, ErrorMessage = "البريد طويل جدًا")]
    public string? Email
    {
        get => _email;
        // An empty optional field is posted as "", which [EmailAddress] would reject.
        set => _email = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
    private string? _email;

    [StringLength(300, ErrorMessage = "الموضوع طويل جدًا")]
    public string? Subject { get; set; }

    [Required(ErrorMessage = "الرسالة مطلوبة")]
    [StringLength(4000, ErrorMessage = "الرسالة طويلة جدًا")]
    public string Body { get; set; } = "";

    /// <summary>Honeypot: hidden from people, so only bots fill it.</summary>
    public string? Website { get; set; }

    /// <summary>Protected time at which the form was shown.</summary>
    public string? Stamp { get; set; }
}
