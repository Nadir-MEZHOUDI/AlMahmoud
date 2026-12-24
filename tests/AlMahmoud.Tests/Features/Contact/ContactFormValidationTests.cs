using System.ComponentModel.DataAnnotations;
using AlMahmoud.Web.Features.Contact;

namespace AlMahmoud.Tests.Features.Contact;

public class ContactFormValidationTests
{
    [Fact]
    public void BlankEmail_IsTreatedAsMissing()
    {
        var form = new ContactForm { Name = "زائر", Email = "", Body = "السلام عليكم" };
        Assert.Null(form.Email);
        Assert.Empty(Validate(form));
    }

    [Fact]
    public void Valid_Passes()
    {
        var form = new ContactForm { Name = "سامي", Email = "a@b.c", Body = "نص" };
        Assert.Empty(Validate(form));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void MissingName_Fails(string name)
    {
        var form = new ContactForm { Name = name, Body = "x" };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(ContactForm.Name)));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("a@")]
    [InlineData("@b.c")]
    public void InvalidEmail_Fails(string email)
    {
        var form = new ContactForm { Name = "x", Email = email, Body = "b" };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(ContactForm.Email)));
    }

    [Fact]
    public void NullEmail_IsAllowed()
    {
        var form = new ContactForm { Name = "x", Email = null, Body = "b" };
        Assert.Empty(Validate(form));
    }

    [Fact]
    public void NameExceeds200Chars_Fails()
    {
        var form = new ContactForm { Name = new string('أ', 201), Body = "b" };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(ContactForm.Name)));
    }

    [Fact]
    public void BodyExceeds4000Chars_Fails()
    {
        var form = new ContactForm { Name = "x", Body = new string('ا', 4001) };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(ContactForm.Body)));
    }

    [Fact]
    public void EmptyBody_Fails()
    {
        var form = new ContactForm { Name = "x", Body = "" };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(ContactForm.Body)));
    }

    private static List<ValidationResult> Validate(object obj)
    {
        var ctx = new ValidationContext(obj);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(obj, ctx, results, validateAllProperties: true);
        return results;
    }
}