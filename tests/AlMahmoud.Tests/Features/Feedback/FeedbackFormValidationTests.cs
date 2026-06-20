using System.ComponentModel.DataAnnotations;
using AlMahmoud.Data.Entities;
using AlMahmoud.Web.Features.Feedback;

namespace AlMahmoud.Tests.Features.Feedback;

public class FeedbackFormValidationTests
{
    [Fact]
    public void Valid_Passes()
    {
        var form = new FeedbackForm { Type = FeedbackType.Suggestion, Content = "اقتراح" };
        Assert.Empty(Validate(form));
    }

    [Fact]
    public void EmptyContent_Fails()
    {
        var form = new FeedbackForm { Type = FeedbackType.Suggestion, Content = "" };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(FeedbackForm.Content)));
    }

    [Fact]
    public void ContentExceeds4000Chars_Fails()
    {
        var form = new FeedbackForm { Type = FeedbackType.Suggestion, Content = new string('ا', 4001) };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(FeedbackForm.Content)));
    }

    [Fact]
    public void OptionalFields_CanBeNull()
    {
        var form = new FeedbackForm
        {
            Type = FeedbackType.Ifada,
            Content = "إفادة",
            Name = null,
            Contact = null,
            SectionRef = null,
            Quote = null
        };
        Assert.Empty(Validate(form));
    }

    [Fact]
    public void SectionRefExceeds200Chars_Fails()
    {
        var form = new FeedbackForm { Type = FeedbackType.ErrorReport, Content = "x", SectionRef = new string('س', 201) };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(FeedbackForm.SectionRef)));
    }

    private static List<ValidationResult> Validate(object obj)
    {
        var ctx = new ValidationContext(obj);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(obj, ctx, results, validateAllProperties: true);
        return results;
    }
}