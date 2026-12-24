namespace AlMahmoud.Web.Features.Biography;

public static class BiographyToc
{
    public record Item(string Id, int Number, string Title);

    public static readonly IReadOnlyList<Item> Items =
    [
        new("sec1",  1, "النشأة والكفالة"),
        new("sec2",  2, "شيوخه وإجازاته"),
        new("sec3",  3, "تلامذته القريبون وأهل محيطه العلمي"),
        new("sec4",  4, "المشيخة العلمية وأثره في القبائل"),
        new("sec5",  5, "تلامذته من قبائل متعددة"),
        new("sec6",  6, "تلامذته من دولة النيجر"),
        new("sec7",  7, "تلامذته من السعودية"),
        new("sec8",  8, "تلامذته من مصر"),
        new("sec9",  9, "مؤلفاته وآثاره العلمية"),
        new("sec10", 10, "مختارات من أراجيزه العلمية"),
        new("sec11", 11, "رحلات الحج"),
    ];
}
