using AlMahmoud.Web.Features.Contact;

namespace AlMahmoud.Tests.Features.Contact;

public class SpamFilterTests
{
    private static readonly TimeSpan Slow = TimeSpan.FromSeconds(20);

    [Theory]
    [InlineData("فاطمة", null, "السلام عليكم، كيف أحصل على نسخة من الترجمة؟")]
    [InlineData("سالم", "تصويب", "في الفصل الثاني خطأ، انظر https://example.org/page")]
    [InlineData("سالم", null, "تواصلوا معي على https://wa.me/213000000 بارك الله فيكم")]
    [InlineData("محمد", "Question", "Hello, where can I find the book?")]
    public void RealMessages_GoToInbox(string name, string? subject, string body) =>
        Assert.Null(SpamFilter.Check(new ContactForm { Name = name, Subject = subject, Body = body }, Slow));

    [Theory]
    [InlineData("Robertpsype", "Hi, I wanted to know your price.")]
    [InlineData("SeregaG", "Здравствуйте. Хотел уточнить")]
    [InlineData("زائر", "<a href=https://example.org>رابط</a>")]
    [InlineData("Davidtop", "سعر مليون رسالة هو 59 دولارًا. https://t.me/Example")]
    public void Advertising_IsSpam(string name, string body) =>
        Assert.NotNull(SpamFilter.Check(new ContactForm { Name = name, Body = body }, Slow));

    [Fact]
    public void BotSignals_AreSpam_EvenInArabic()
    {
        var form = new ContactForm { Name = "زائر", Body = "السلام عليكم" };
        Assert.NotNull(SpamFilter.Check(form, null));
        Assert.NotNull(SpamFilter.Check(form, TimeSpan.FromSeconds(1)));
        form.Website = "x";
        Assert.NotNull(SpamFilter.Check(form, Slow));
    }
}
