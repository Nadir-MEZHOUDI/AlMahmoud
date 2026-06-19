namespace AlMahmoud.Data.Entities;

/// <summary>حالة مراجعة الإرساليات الخاضعة لموافقة الشيخ/الإدارة.</summary>
public enum ReviewStatus
{
    Pending = 0,
    Accepted = 1,
    Rejected = 2
}

/// <summary>نوع الإفادة الواردة من الزائر.</summary>
public enum FeedbackType
{
    /// <summary>ملاحظة حول خطأ في النص (تاريخ، اسم، إملاء…).</summary>
    ErrorReport = 0,
    /// <summary>اقتراح لتحسين الموقع أو المحتوى.</summary>
    Suggestion = 1,
    /// <summary>إفادة علمية أو إضافة على الترجمة.</summary>
    Ifada = 2
}
