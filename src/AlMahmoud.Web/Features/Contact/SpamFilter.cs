using System.Text.RegularExpressions;

namespace AlMahmoud.Web.Features.Contact;

/// <summary>
/// Decides whether a contact message goes to the spam folder. Nothing is rejected or deleted:
/// a wrong guess is still readable by the admin and can be moved back to the inbox.
/// </summary>
public static partial class SpamFilter
{
    public static readonly TimeSpan MinFillTime = TimeSpan.FromSeconds(3);

    /// <param name="fillTime">Time between showing and sending the form; null when it cannot be proven.</param>
    /// <returns>The reason shown to the admin, or null for a normal message.</returns>
    public static string? Check(ContactForm form, TimeSpan? fillTime)
    {
        if (!string.IsNullOrEmpty(form.Website))
            return "حقل مخفي مملوء";
        if (fillTime is null || fillTime < MinFillTime)
            return "إرسال آلي";

        var text = $"{form.Name}\n{form.Subject}\n{form.Body}";
        if (MarkupLink().IsMatch(text))
            return "روابط دعائية";
        if (!ArabicLetter().IsMatch(text))
            return "بلا نص عربي";
        if (ChatLink().IsMatch(text) && Price().IsMatch(text))
            return "إعلان";
        return null;
    }

    [GeneratedRegex(@"<a\s+href|\[url", RegexOptions.IgnoreCase)]
    private static partial Regex MarkupLink();

    [GeneratedRegex(@"[\u0621-\u064A]")]
    private static partial Regex ArabicLetter();

    [GeneratedRegex(@"\b(t\.me|wa\.me|telegram\.me)/", RegexOptions.IgnoreCase)]
    private static partial Regex ChatLink();

    [GeneratedRegex(@"\$|دولار|يورو|USD|EUR", RegexOptions.IgnoreCase)]
    private static partial Regex Price();
}
