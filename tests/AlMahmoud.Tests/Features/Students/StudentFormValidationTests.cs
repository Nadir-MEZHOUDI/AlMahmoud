using System.ComponentModel.DataAnnotations;
using AlMahmoud.Web.Features.Students;

namespace AlMahmoud.Tests.Features.Students;

public class StudentFormValidationTests
{
    [Fact]
    public void Valid_Passes()
    {
        var form = new StudentForm { FullName = "سامي" };
        Assert.Empty(Validate(form));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void MissingFullName_Fails(string? name)
    {
        var form = new StudentForm { FullName = name! };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(StudentForm.FullName)));
    }

    [Fact]
    public void OptionalFields_CanBeNull()
    {
        var form = new StudentForm
        {
            FullName = "سامي",
            Tribe = null,
            Country = null,
            SubjectsStudied = null,
            Period = null,
            Contact = null,
            Notes = null
        };
        Assert.Empty(Validate(form));
    }

    [Fact]
    public void FullNameExceeds200Chars_Fails()
    {
        var form = new StudentForm { FullName = new string('س', 201) };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(StudentForm.FullName)));
    }

    [Fact]
    public void SubjectsStudiedExceeds2000Chars_Fails()
    {
        var form = new StudentForm { FullName = "x", SubjectsStudied = new string('ا', 2001) };
        Assert.Contains(Validate(form), v => v.MemberNames.Contains(nameof(StudentForm.SubjectsStudied)));
    }

    private static List<ValidationResult> Validate(object obj)
    {
        var ctx = new ValidationContext(obj);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(obj, ctx, results, validateAllProperties: true);
        return results;
    }
}