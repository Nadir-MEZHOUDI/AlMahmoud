# خطة تنفيذ موقع ترجمة الشيخ العلامة المحمود بن محمد أالغ الأنصاري

> **وثيقة تسليم لوكيل تنفيذ (AI Implementation Agent).** اقرأها كاملة قبل البدء. النص العربي للمحتوى يُنقَل حرفيًا من المصدر؛ لا تُعِد صياغته. الكود والتعليقات والقرارات المعمارية مُلزِمة.

---

## 0. ملخّص تنفيذي

موقع سيرة علمية (ترجمة) للشيخ العلامة المحمود بن محمد أالغ الأنصاري. عربي بالكامل، اتجاه RTL، بهوية بصرية مستوحاة من المخطوطات الإسلامية (بُنّي دافئ + ذهبي + ورق كريمي).

| العنصر | القرار |
|---|---|
| الإطار | **Blazor Web App — .NET 10** (InteractiveServer، `--empty`) |
| قاعدة البيانات | **SQLite** للتطوير ← **PostgreSQL** للنشر (عبر EF Core، محايد المزوّد) |
| ORM | EF Core 10 + `IDbContextFactory<AppDbContext>` |
| التصميم | **TailwindCSS v4** (CSS-first، `@theme`) — مصدر واحد مركزي `Styles/app.tailwind.css` ← يُبنى إلى `wwwroot/app.css` |
| البنية | **Vertical Slices** — مجلد `Features/` لكل ميزة |
| الأسلوب | **مركزي موحَّد** — كل الأنماط في `app.css` عبر `@layer components`؛ **ممنوع** أي `*.razor.css` أو `style=""` أو أنماط لكل صفحة |
| الإدارة | لوحة `/admin` محمية بـ **ASP.NET Core Identity** (حساب مدير مزروع، لا تسجيل عام) |
| السيرة | **صفحة واحدة + فهرس جانبي** (scroll-spy) |
| الاستضافة | Kestrel خلف Nginx على Ubuntu (خدمة systemd) |

**مصدر المحتوى (استعمله دائمًا):**
`G:\المكتبة الاسلامية\الشيخ المحمود بن محمد الاغ الأنصاري`

---

## 1. الحالة الراهنة (أُنجز مسبقًا — لا تُعِد إنشاءه)

تم سَقْل الحل والمشاريع وطبقة البيانات الأساسية:

```
AlMahmoude/
├── AlMahmoud.sln
└── src/
    ├── AlMahmoud.Web/                 # Blazor Web App (Server, empty)
    │   ├── Components/                # App.razor, Routes.razor, _Imports.razor
    │   │   ├── Layout/                # MainLayout, ReconnectModal (افتراضي القالب)
    │   │   └── Pages/                 # Home, Error, NotFound (افتراضي القالب)
    │   ├── wwwroot/app.css
    │   └── Program.cs
    └── AlMahmoud.Data/
        ├── Entities/
        │   ├── Message.cs             ✅ جاهز
        │   └── Student.cs             ✅ جاهز
        └── AppDbContext.cs            ✅ جاهز (Messages, Students)
```

الحزم المضافة: `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Sqlite` (في Data)، و`Microsoft.EntityFrameworkCore.Design` (في Web).

**مهمتك:** إعادة تنظيم Web إلى بنية `Features/`، إضافة Tailwind v4، بناء الصفحات والخدمات والإدارة، واستيراد المحتوى.

---

## 2. البنية المستهدفة (Vertical Slices)

```
src/AlMahmoud.Web/
├── Program.cs
├── Styles/
│   └── app.tailwind.css              # مصدر Tailwind الوحيد (القسم 4)
├── tools/
│   └── tailwindcss.exe               # Tailwind v4 standalone CLI (القسم 4.1)
├── wwwroot/
│   ├── app.css                       # ناتج البناء — لا تحرّره يدويًا
│   ├── fonts/                         # خطوط Noto المحلية (اختياري للأوفلاين)
│   └── files/
│       ├── ترجمة-الشيخ-المحمود.pdf    # نسخة التحميل الكاملة
│       └── ijazat/                    # نماذج الإجازات PDF
├── Components/
│   ├── App.razor                     # عدّل: lang=ar dir=rtl + الخطوط
│   ├── Routes.razor
│   └── _Imports.razor                # أضف using للـ Features والـ Shared
├── Shared/
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   ├── NavMenu.razor
│   │   └── Footer.razor
│   └── Components/
│       ├── PageHero.razor            # بطاقة عنوان موحّدة لرأس كل صفحة
│       ├── SectionCard.razor         # غلاف قسم موحّد
│       └── FormField.razor           # حقل إدخال موحّد (label+input+validation)
└── Features/
    ├── Home/
    │   └── Home.razor                # @page "/"
    ├── Biography/
    │   ├── Biography.razor           # @page "/biography" — يركّب المكوّنات + الفهرس الجانبي
    │   ├── BiographySection.razor    # غلاف موحّد لكل فصل (رقم + عنوان + رابط إبلاغ خطأ)
    │   ├── BiographyToc.cs           # سجل الفصول (Id, Number, Title) — مصدر واحد للعناوين والفهرس
    │   └── Sections/                 # مكوّن مستقل لكل فصل، نصّه حرفي من الـ docx
    │       ├── Section01_Nashaa.razor
    │       ├── Section02_Shuyukh.razor
    │       ├── Section03_TalamithQuraba.razor
    │       ├── Section04_Mashyakha.razor
    │       ├── Section05_QabailMutaaddida.razor
    │       ├── Section06_Niger.razor
    │       ├── Section07_Saudi.razor
    │       ├── Section08_Misr.razor
    │       ├── Section09_Muallafat.razor
    │       ├── Section10_Arajiz.razor
    │       └── Section11_Hajj.razor
    ├── Asaneed/
    │   ├── Asaneed.razor             # @page "/asaneed"
    │   └── AsaneedContent.cs         # من ملفات الـ md المصدرية
    ├── Ijazat/
    │   ├── Ijazat.razor              # @page "/ijazat"  (معرض PDF)
    │   └── IjazaModels.cs            # IjazaSample (عنوان، وصف، مسار، حجم)
    ├── Contact/
    │   ├── Contact.razor             # @page "/contact"  (تواصل معنا)
    │   ├── ContactForm.cs            # نموذج إدخال + Data Annotations
    │   └── MessageService.cs
    ├── Students/
    │   ├── Attest.razor              # @page "/students/attest"  (إثبات التلقي عن الشيخ)
    │   ├── StudentsList.razor        # @page "/students"  (المقبولون فقط)
    │   ├── StudentForm.cs
    │   └── StudentService.cs
    ├── Feedback/                     # ملاحظات الأخطاء + الاقتراحات + الإفادات
    │   ├── ReportError.razor         # @page "/feedback/error"   (يقبل ?ref= من فصل السيرة)
    │   ├── Suggest.razor             # @page "/feedback/suggest" (اقتراح/إفادة)
    │   ├── FeedbackFormCard.razor    # مكوّن نموذج مشترك (Type مُمرَّر)
    │   ├── FeedbackForm.cs           # نموذج إدخال + Data Annotations
    │   └── FeedbackService.cs
    └── Admin/
        ├── AdminLayout.razor         # تخطيط فرعي + حماية [Authorize]
        ├── Dashboard.razor           # @page "/admin"
        ├── Messages.razor            # @page "/admin/messages"
        ├── Students.razor            # @page "/admin/students"  (موافقة الشيخ: قبول/رفض)
        └── Feedback.razor            # @page "/admin/feedback"  (تصفية بالنوع + قبول/رفض)
```

**ملاحظة Blazor:** الموجّه يفحص الـ assembly بالكامل، فموضع `@page` داخل `Features/` لا يؤثر على المسار. ضع `@namespace AlMahmoud.Web.Features.X` أو اعتمد المساحة الافتراضية المبنية على المجلد.

---

## 3. طبقة البيانات (AlMahmoud.Data)

### 3.1 الكيانات (جاهزة — للمرجع)

`Message` (تواصل معنا): `Id, Name, Email?, Subject?, Body, IsRead, CreatedAt, ExtraJson?`

`Student` (إثبات التلقي): `Id, FullName, Tribe?, Country?, SubjectsStudied?, Period?, Contact?, Notes?, Status, ReviewNote?, CreatedAt, ExtraJson?`

`Feedback` (ملاحظات/اقتراحات/إفادات): `Id, Type, Name?, Contact?, SectionRef?, Quote?, Content, Status, AdminNotes?, CreatedAt, ExtraJson?`

التعدادات (محفوظة كنصوص عبر `HasConversion<string>`):
- `ReviewStatus { Pending, Accepted, Rejected }` — حالة موافقة الشيخ على الطالب أو على الإفادة.
- `FeedbackType { ErrorReport, Suggestion, Ifada }`.

> **سير العمل:** كل إرسالية عامة تُحفظ بحالة `Pending` ولا تظهر للعامة قبل قبول الشيخ في لوحة الإدارة. الطالب المقبول يظهر في `/students` (وقد يُضاف نصه للترجمة)؛ الإفادة المقبولة قد تُدمَج بعد التدقيق.

> `ExtraJson` = عمود مرن (string). في SQLite يُخزَّن TEXT؛ عند التحويل لـ PostgreSQL اضبطه `jsonb` عبر `.HasColumnType("jsonb")` داخل `OnModelCreating` بشرط مزوّد Npgsql.

### 3.2 إضافة Identity (للوحة الإدارة)

1. أضف للـ Data: `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (10.0.*).
2. حوّل `AppDbContext` إلى `IdentityDbContext<IdentityUser>`:
   ```csharp
   public class AppDbContext(DbContextOptions<AppDbContext> options)
       : IdentityDbContext<IdentityUser>(options)
   {
       public DbSet<Message> Messages => Set<Message>();
       public DbSet<Student> Students => Set<Student>();
       protected override void OnModelCreating(ModelBuilder b)
       {
           base.OnModelCreating(b);   // مهم: قبل إعدادات Identity
           // ... إعدادات Message/Student الحالية
       }
   }
   ```
3. لا تسجيل عام. مدير واحد مزروع عند الإقلاع (القسم 7.3).

### 3.3 الهجرات (Migrations)

```powershell
dotnet tool install --global dotnet-ef --version 10.*   # إن لم يكن مثبتًا
dotnet ef migrations add InitialCreate `
  --project src/AlMahmoud.Data --startup-project src/AlMahmoud.Web
dotnet ef database update `
  --project src/AlMahmoud.Data --startup-project src/AlMahmoud.Web
```

التطبيق يستدعي `db.Database.MigrateAsync()` عند الإقلاع (القسم 7.3).

---

## 4. نظام التصميم — TailwindCSS v4 (مركزي موحَّد)

> هذا هو القلب. **كل الأنماط هنا.** الصفحات تستهلك أصنافًا دلالية فقط (`.section-card`, `.btn-primary`, `.para` …) + أدوات Tailwind. **لا أنماط مضمّنة، لا ملفات `.razor.css`.**

### 4.1 سلسلة البناء (بدون Node)

استخدم **Tailwind v4 standalone CLI** (ملف تنفيذي واحد):

1. نزّل `tailwindcss-windows-x64.exe` من إصدارات `tailwindlabs/tailwindcss` ← ضعه في `src/AlMahmoud.Web/tools/tailwindcss.exe`.
2. أضف هدف MSBuild في `AlMahmoud.Web.csproj`:
   ```xml
   <Target Name="BuildTailwind" BeforeTargets="Build">
     <Exec Command="tools\tailwindcss.exe -i Styles/app.tailwind.css -o wwwroot/app.css --minify"
           WorkingDirectory="$(MSBuildProjectDirectory)" />
   </Target>
   ```
3. للتطوير المباشر: `tools\tailwindcss.exe -i Styles/app.tailwind.css -o wwwroot/app.css --watch`.

> بديل npm: `npm i tailwindcss @tailwindcss/cli` ثم نفس أمر `-i/-o`. اختر الـ standalone لتفادي اعتماد Node.

### 4.2 `Styles/app.tailwind.css` (النظام الكامل — انسخه كما هو)

```css
@import "tailwindcss";

/* فحص محتوى Razor تلقائيًا */
@source "../Features/**/*.razor";
@source "../Shared/**/*.razor";
@source "../Components/**/*.razor";

/* ============ Design Tokens ============ */
@theme {
  /* الألوان — لوحة المخطوطة الإسلامية */
  --color-paper:       #f7f1e6;
  --color-paper-soft:  #fbf6ec;
  --color-paper-card:  rgba(255,255,255,.45);
  --color-ink:         #23170f;
  --color-ink-soft:    #4a3826;
  --color-brand:       #5a351f;
  --color-brand-dark:  #332018;
  --color-brand-light: #76502e;
  --color-gold:        #c6a16b;
  --color-gold-soft:   #d1b184;
  --color-gold-deep:   #a36c37;
  --color-line:        #d9c29c;

  /* الخطوط */
  --font-naskh:    "Noto Naskh Arabic", serif;
  --font-kufi:     "Noto Kufi Arabic", sans-serif;
  --font-nastaliq: "Noto Nastaliq Urdu", serif;

  /* أنصاف أقطار */
  --radius-card: 14px;
}

/* ============ Base ============ */
@layer base {
  html { direction: rtl; }
  body {
    @apply bg-paper text-ink font-naskh;
    line-height: 1.9;
    background-image: radial-gradient(rgba(198,161,107,.06) 1px, transparent 1px);
    background-size: 22px 22px;
  }
  h1, h2, h3, h4 { @apply font-kufi text-brand; line-height: 1.5; }
  a { @apply text-brand-light transition-colors; }
  a:hover { @apply text-gold-deep; }
  ::selection { background: var(--color-gold-soft); color: var(--color-brand-dark); }
}

/* ============ Components (الأصناف الدلالية الموحّدة) ============ */
@layer components {

  /* تخطيط */
  .container-page { @apply mx-auto w-full max-w-6xl px-4 md:px-6; }
  .stack          { @apply flex flex-col gap-6; }

  /* شريط التنقل */
  .navbar     { @apply sticky top-0 z-40 border-b border-line/60 bg-paper-soft/85 backdrop-blur; }
  .nav-inner  { @apply container-page flex items-center justify-between h-16; }
  .nav-brand  { @apply font-kufi font-bold text-lg text-brand; }
  .nav-link   { @apply px-3 py-2 rounded-lg font-kufi text-sm text-ink-soft hover:bg-gold/15 hover:text-brand; }
  .nav-link-active { @apply bg-brand text-paper-soft hover:bg-brand hover:text-paper-soft; }

  /* بطاقة عنوان الصفحة (Hero) */
  .page-hero  { @apply relative overflow-hidden rounded-2xl px-6 py-12 md:py-16 text-center text-paper-soft mb-10; }
  .page-hero  { background: linear-gradient(145deg,#332018,#7b4e31 55%,#e5c795); }
  .page-hero h1 { @apply font-kufi text-3xl md:text-4xl font-bold text-paper-soft mb-3; }
  .page-hero p  { @apply text-gold-soft/95 max-w-2xl mx-auto; }

  /* البطاقات والأقسام */
  .card         { @apply rounded-[var(--radius-card)] border border-line bg-white/55 p-5 md:p-6 shadow-sm; }
  .section-card { @apply card scroll-mt-24; }
  .section-head { @apply flex items-center gap-3 mb-5 border-b border-gold-soft pb-3; }
  .section-num  { @apply inline-flex items-center justify-center w-9 h-9 rounded-full bg-brand text-paper-soft font-kufi text-sm shrink-0; }
  .section-title{ @apply font-kufi text-xl md:text-2xl text-brand m-0; }
  .subhead      { @apply font-kufi text-brand-light text-base mt-6 mb-2 pr-3 border-r-4 border-gold-soft; }

  /* فقرات النص */
  .para { @apply text-justify rounded-md bg-paper-card px-3 py-2 mb-3 leading-loose; }

  /* بطاقة الأرجوزة/الشعر */
  .poem-card { @apply rounded-xl border border-gold-soft bg-white/60 px-4 py-3 mb-4; }
  .poem-card pre { @apply whitespace-pre-wrap text-right font-naskh leading-loose m-0; }

  /* الفهرس الجانبي (scroll-spy) */
  .toc        { @apply sticky top-24 hidden lg:block; }
  .toc-list   { @apply flex flex-col gap-1; }
  .toc-link   { @apply block rounded-lg px-3 py-2 font-kufi text-sm text-ink-soft border-r-4 border-transparent hover:bg-gold/10; }
  .toc-link-active { @apply bg-gold/15 text-brand border-gold; }

  /* الأزرار */
  .btn          { @apply inline-flex items-center justify-center gap-2 rounded-xl px-5 py-2.5 font-kufi text-sm font-bold transition cursor-pointer; }
  .btn-primary  { @apply btn bg-brand text-paper-soft hover:bg-brand-dark; }
  .btn-outline  { @apply btn border border-brand text-brand hover:bg-brand hover:text-paper-soft; }
  .btn-gold     { @apply btn bg-gold text-brand-dark hover:bg-gold-soft; }

  /* النماذج */
  .field        { @apply flex flex-col gap-1.5 mb-4; }
  .field-label  { @apply font-kufi text-sm text-brand; }
  .field-input,
  .field-textarea { @apply rounded-xl border border-line bg-white/70 px-4 py-2.5 font-naskh text-ink outline-none focus:border-gold focus:ring-2 focus:ring-gold/30; }
  .field-textarea { @apply min-h-32 resize-y; }
  .field-error  { @apply text-sm text-red-700; }
  .form-card    { @apply card max-w-2xl mx-auto; }

  /* معرض الإجازات */
  .gallery      { @apply grid gap-5 sm:grid-cols-2 lg:grid-cols-3; }
  .ijaza-card   { @apply card flex flex-col gap-3 hover:shadow-md transition; }
  .ijaza-title  { @apply font-kufi text-brand; }
  .ijaza-meta   { @apply text-sm text-ink-soft; }

  /* الجداول (الإدارة) */
  .table-wrap   { @apply card overflow-x-auto p-0; }
  .data-table   { @apply w-full text-right border-collapse; }
  .data-table th{ @apply font-kufi text-sm text-paper-soft bg-brand px-4 py-3; }
  .data-table td{ @apply px-4 py-3 border-b border-line/60 align-top; }

  /* شارات */
  .badge        { @apply inline-block rounded-full px-3 py-0.5 text-xs font-kufi; }
  .badge-pending{ @apply badge bg-amber-100 text-amber-800; }
  .badge-ok     { @apply badge bg-emerald-100 text-emerald-800; }

  /* تذييل */
  .footer       { @apply mt-16 border-t border-line bg-paper-soft/70; }
  .footer-inner { @apply container-page py-8 text-center text-sm text-ink-soft; }
}
```

### 4.3 الخطوط

في `Components/App.razor` ضمن `<head>` (قبل `app.css`):

```html
<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link href="https://fonts.googleapis.com/css2?family=Noto+Kufi+Arabic:wght@400;700&family=Noto+Naskh+Arabic:wght@400;700&family=Noto+Nastaliq+Urdu&display=swap" rel="stylesheet">
```

> للأوفلاين/الإنتاج المعزول: نزّل خطوط Noto إلى `wwwroot/fonts/` وعرّفها بـ `@font-face` داخل `app.tailwind.css` بدل رابط Google.

---

## 5. الصفحات وهيكل Razor

> القاعدة في كل صفحة: استعمل الأصناف الدلالية المركزية فقط. أمثلة الهيكل أدناه **مُلزِمة الشكل**، والمحتوى العربي يُملأ من المصدر.

### 5.1 `Components/App.razor` (تعديل)

```razor
<!DOCTYPE html>
<html lang="ar" dir="rtl">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <base href="/" />
    <!-- روابط خطوط Noto (القسم 4.3) -->
    <link rel="stylesheet" href="@Assets["app.css"]" />
    <HeadOutlet />
</head>
<body>
    <Routes />
    <script src="@Assets["_framework/blazor.web.js"]"></script>
</body>
</html>
```

### 5.2 `Shared/Layout/MainLayout.razor`

```razor
@inherits LayoutComponentBase
<NavMenu />
<main class="container-page py-8 min-h-[70vh]">
    @Body
</main>
<Footer />
```

### 5.3 `Shared/Layout/NavMenu.razor`

```razor
<nav class="navbar">
  <div class="nav-inner">
    <a class="nav-brand" href="/">الشيخ المحمود الأنصاري</a>
    <div class="flex items-center gap-1">
      <NavLink class="nav-link" ActiveClass="nav-link-active" href="/" Match="NavLinkMatch.All">الرئيسية</NavLink>
      <NavLink class="nav-link" ActiveClass="nav-link-active" href="/biography">الترجمة</NavLink>
      <NavLink class="nav-link" ActiveClass="nav-link-active" href="/asaneed">الأسانيد</NavLink>
      <NavLink class="nav-link" ActiveClass="nav-link-active" href="/ijazat">الإجازات</NavLink>
      <NavLink class="nav-link" ActiveClass="nav-link-active" href="/students">التلاميذ</NavLink>
      @* المشاركة: قائمة منسدلة تجمع إثبات التلقي + الإبلاغ عن خطأ + اقتراح/إفادة *@
      <NavLink class="nav-link" ActiveClass="nav-link-active" href="/students/attest">إثبات التلقي</NavLink>
      <NavLink class="nav-link" ActiveClass="nav-link-active" href="/feedback/error">إبلاغ عن خطأ</NavLink>
      <NavLink class="nav-link" ActiveClass="nav-link-active" href="/feedback/suggest">اقتراح / إفادة</NavLink>
      <NavLink class="nav-link" ActiveClass="nav-link-active" href="/contact">تواصل معنا</NavLink>
    </div>
  </div>
</nav>
```
> على الجوال: حوّل الروابط إلى قائمة منسدلة (زر hamburger) باستخدام أدوات Tailwind فقط (`hidden md:flex` + حالة فتح).

### 5.4 `Features/Home/Home.razor`

```razor
@page "/"
<PageTitle>ترجمة الشيخ العلامة المحمود بن محمد أالغ الأنصاري</PageTitle>

<section class="page-hero">
  <h1>الشيخ العلامة المحمود بن محمد أالغ الأنصاري</h1>
  <p>سيرة علمية جامعة — نشأته، شيوخه وإجازاته، تلامذته في القبائل والأمصار، مؤلفاته وأراجيزه.</p>
  <div class="flex justify-center gap-3 mt-6">
    <a class="btn-gold" href="/biography">اقرأ الترجمة</a>
    <a class="btn-outline" href="/files/ترجمة-الشيخ-المحمود.pdf" target="_blank">تحميل PDF</a>
  </div>
</section>

<div class="grid gap-5 md:grid-cols-3">
  <!-- بطاقات روابط: الترجمة، الأسانيد، الإجازات — كل واحدة .card -->
</div>
```

### 5.5 `Features/Biography/` — مكوّن مستقل لكل فصل + فهرس جانبي

**القرار:** كل فصل من الترجمة **مكوّن Razor مستقل** داخل `Sections/`، نصّه مكتوب حرفيًا في المكوّن (من المصدر الأم `ترجمة-شيخي(1).docx`). الستايل يبقى مركزيًا: المكوّنات تستعمل أصناف `.section-card / .para / .subhead / .poem-card` فقط — **بلا أي `*.razor.css` أو `style=""`**.

**مصدر المتن — حرفي لا من DB:** متن الترجمة (الفصول الـ11) **حرفي في المكوّنات**، لا يُجلَب من قاعدة البيانات. السبب: نص قانوني ثابت لسيرة عالم، يُراجَع في git، يُعرَض ثابتًا (أداء + SEO)، والتصحيحات (تواريخ/إملاء) تُطبَّق **كتعديل كود متعمَّد** ناتج عن مراجعة بلاغات الأخطاء — لا كتحرير عابر من لوحة الإدارة.

**استثناء التلاميذ (هجين):** أقسام التلاميذ (3، 5، 6، 7، 8) تجمع جزأين:
1. الأسماء التاريخية → **حرفية** في المكوّن.
2. التلاميذ المقبولون حديثًا → من **قاعدة البيانات** عبر مكوّن `<ApprovedStudents Section="sec3" />` يعرض `Student` بحالة `Accepted` المناسبين للقسم. هذه هي غاية «إثبات التلقي»: أن يُذكَر صاحبه في الترجمة بعد موافقة الشيخ، دون إعادة نشر. (الإفادات المقبولة تُلحَق بالأسلوب نفسه في مرحلة لاحقة.)

**مصدر النص:** النص حرفيًا من الـ docx؛ **تنظيم الفصول الـ11 وعناوينها** من نسخة HTML المنسّقة فقط.

**`BiographyToc.cs`** — مصدر واحد لعناوين الفصول وأرقامها (يمنع التكرار بين المكوّنات والفهرس):
```csharp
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
        new("sec10",10, "مختارات من أراجيزه العلمية"),
        new("sec11",11, "رحلات الحج"),
    ];
}
```

**`BiographySection.razor`** — الغلاف الموحّد لكل فصل (يضمن ثبات الشكل ورابط الإبلاغ عن خطأ):
```razor
@code {
    [Parameter, EditorRequired] public BiographyToc.Item Meta { get; set; } = default!;
    [Parameter] public RenderFragment ChildContent { get; set; } = default!;
}
<article id="@Meta.Id" class="section-card">
  <header class="section-head">
    <span class="section-num">@Meta.Number.ToString("D2")</span>
    <h2 class="section-title">@Meta.Title</h2>
    <a class="toc-link mr-auto text-xs" href="@($"/feedback/error?ref={Uri.EscapeDataString(Meta.Title)}")">أبلغ عن خطأ</a>
  </header>
  @ChildContent
</article>
```

**مثال مكوّن فصل — `Sections/Section01_Nashaa.razor`:**
```razor
<BiographySection Meta="BiographyToc.Items[0]">
  <p class="para">ولد في إنغوي قرب تكرتن عام 2631هــ، @* TODO: تدقيق التاريخ *@ ومات أبوه، وهو دون سن التمييز، وكفله عمه محمدُ (قد).</p>
</BiographySection>
```
> بقية المكوّنات بنفس النمط: `<BiographySection Meta="BiographyToc.Items[n]"> … <p class="para">…</p> … </BiographySection>`.
> - الفصل 5: استعمل `<h3 class="subhead">` لكل قبيلة (تنسلمت، إبضيضين، إبلنغتن، إبجن، أشريفن، كل أظر، كل أبكت).
> - الفصل 10: كل أرجوزة في `<div class="poem-card"><pre>…</pre></div>` بإعادة تركيب الشطور يدويًا من جداول الـ docx (القسم 10).

**`Biography.razor`** — يركّب المكوّنات ويبني الفهرس من `BiographyToc`:
```razor
@page "/biography"
@using AlMahmoud.Web.Features.Biography.Sections
<PageTitle>الترجمة — السيرة العلمية</PageTitle>

<section class="page-hero"><h1>الترجمة</h1><p>السيرة العلمية في أحد عشر فصلًا</p></section>

<div class="grid lg:grid-cols-[1fr_280px] gap-8">
  <div class="stack">
    <Section01_Nashaa />
    <Section02_Shuyukh />
    <Section03_TalamithQuraba />
    <Section04_Mashyakha />
    <Section05_QabailMutaaddida />
    <Section06_Niger />
    <Section07_Saudi />
    <Section08_Misr />
    <Section09_Muallafat />
    <Section10_Arajiz />
    <Section11_Hajj />
  </div>
  <aside class="toc">
    <nav class="toc-list">
      @foreach (var s in BiographyToc.Items)
      {
        <a class="toc-link" href="#@s.Id">@s.Number.ToString("D2") — @s.Title</a>
      }
    </nav>
  </aside>
</div>
```
**scroll-spy:** `wwwroot/js/scrollspy.js` يراقب `.section-card` عبر `IntersectionObserver` ويضيف `toc-link-active` للرابط المطابق؛ استدعِه في `OnAfterRenderAsync(firstRender)` (تحسيني — الصفحة تعمل بدونه).

### 5.6 `Features/Asaneed/Asaneed.razor`

مصدر المحتوى (ملفات md):
`G:\...\مرجع أسانيد وإجازات الشيخ المحمود\تراجم رجال الأسانيد وشيوخ الشيخ المحمود.md`
`G:\...\قائمة كتب الشيخ المحمود ونماذج صياغة إجازة مستقلة لكل كتاب.md`

اعرضها بأقسام `.section-card`. إن رغبت في عرض Markdown، استعمل `Markdig` لتحويله إلى HTML آمن وقت التحميل.

### 5.7 `Features/Ijazat/Ijazat.razor` (معرض PDF)

```razor
@page "/ijazat"
<section class="page-hero"><h1>نماذج الإجازات</h1><p>صور ونماذج مرجعية لصيغ الإجازات</p></section>
<div class="gallery">
  @foreach (var x in IjazaSamples.All)
  {
    <div class="ijaza-card">
      <div class="ijaza-title">@x.Title</div>
      <div class="ijaza-meta">@x.Description • @x.SizeLabel</div>
      <div class="flex gap-2 mt-auto">
        <a class="btn-outline" href="@x.Path" target="_blank">تصفّح</a>
        <a class="btn-primary" href="@x.Path" download>تحميل</a>
      </div>
    </div>
  }
</div>
```
انسخ ملفات PDF من مجلدي `نماذج إجازات` و`نماذج إجازات للاستلهام` إلى `wwwroot/files/ijazat/` وعرّفها في `IjazaSamples.All`.

### 5.8 `Features/Contact/` (رسائل → DB)

**`ContactForm.cs`** — نموذج إدخال مع `[Required]`, `[EmailAddress]`, `[StringLength]`.
**`MessageService.cs`**
```csharp
public class MessageService(IDbContextFactory<AppDbContext> factory)
{
    public async Task SaveAsync(ContactForm form, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        db.Messages.Add(new Message {
            Name = form.Name, Email = form.Email, Subject = form.Subject, Body = form.Body
        });
        await db.SaveChangesAsync(ct);
    }
}
```
**`Contact.razor`** — `EditForm` + `DataAnnotationsValidator`، أصناف `.form-card / .field / .field-input / .field-textarea / .btn-primary`، رسالة نجاح بعد الحفظ. استعمل anti-forgery الافتراضي.

### 5.9 `Features/Students/` (إثبات التلقي + قائمة عامة)

- `Attest.razor` (`/students/attest`): «إثبات التلقي عن الشيخ». `EditForm` يحفظ `Student` بحالة `ReviewStatus.Pending` عبر `StudentService`. حقول: الاسم الكامل، القبيلة/البلد، ما تلقّاه عن الشيخ، الفترة، وسيلة التواصل، ملاحظات. تنويه واضح: «يُذكَر اسمك في ترجمة الشيخ **بعد مراجعته وموافقته**». رسالة بعد الإرسال: «جزاك الله خيرًا، طلبك قيد مراجعة الشيخ».
- `StudentsList.razor` (`/students`): يعرض `Where(s => s.Status == ReviewStatus.Accepted)` فقط، مرتّبًا، في بطاقات.
- `StudentService.cs`: `SaveAsync`, `GetAcceptedAsync`, `GetPendingAsync`, `SetStatusAsync(id, ReviewStatus, note?)` — كلها عبر `IDbContextFactory`.

### 5.9.1 `Features/Feedback/` (أخطاء + اقتراحات + إفادات)

كيان واحد `Feedback` بنوع `FeedbackType`، يخدم ثلاثة مداخل:

- `ReportError.razor` (`/feedback/error`): الإبلاغ عن خطأ. يقبل معامل استعلام `?ref=<عنوان الفصل>` و`?quote=<النص>` لتعبئة `SectionRef`/`Quote` تلقائيًا عند القدوم من فصل في السيرة. حقول: موضع الخطأ (مُعبّأ)، النص الحالي، التصحيح المقترح (`Content`)، الاسم/التواصل (اختياري).
- `Suggest.razor` (`/feedback/suggest`): اقتراح أو إفادة. مبدّل بين `Suggestion` و`Ifada`، ثم `Content` + الاسم/التواصل.
- `FeedbackFormCard.razor`: مكوّن نموذج مشترك يستقبل `FeedbackType` ويعرض الحقول المناسبة (يُخفي موضع/نص الخطأ لغير `ErrorReport`).
- `FeedbackService.cs`: `SaveAsync(FeedbackForm)`, `GetByTypeAsync(type, status?)`, `SetStatusAsync(id, ReviewStatus, adminNotes?)`.

> **ربط بالتدقيق:** في `Biography.razor` أضف بجانب كل `.section-card` رابطًا صغيرًا «أبلغ عن خطأ في هذا الفصل» يوجّه إلى `/feedback/error?ref={s.Title}`. هذا يحوّل حاجة تدقيق التواريخ/الأراجيز (القسم 10) إلى مسار تشاركي.

### 5.10 `Features/Admin/` (محمية)

- `AdminLayout.razor`: غلاف يضيف `<AuthorizeView>`/`[Authorize(Roles="Admin")]` وقائمة جانبية إدارية.
- `Dashboard.razor` (`/admin`): عدّادات (رسائل غير مقروءة، طلاب/إفادات بانتظار موافقة الشيخ).
- `Messages.razor` (`/admin/messages`): جدول `.data-table`، تعليم مقروء/حذف.
- `Students.razor` (`/admin/students`): جدول طلبات إثبات التلقي المعلّقة، أزرار قبول/رفض + حقل ملاحظة الشيخ، وشارات `.badge-pending/.badge-ok`.
- `Feedback.razor` (`/admin/feedback`): جدول الإفادات مع تصفية بالنوع (أخطاء/اقتراحات/إفادات)، عرض `SectionRef`/`Quote`/`Content`، وأزرار قبول/رفض + ملاحظات الإدارة.

كل صفحات الإدارة تحمل `@attribute [Authorize(Roles = "Admin")]`.

---

## 6. التحقق من الصحة والأمان

- نماذج عامة (تواصل/تسجيل): تحقق من جهة الخادم عبر Data Annotations + `DataAnnotationsValidator`؛ anti-forgery مفعّل (`app.UseAntiforgery()` موجود).
- منع الإغراق: حد طول الحقول؛ (اختياري) rate-limiting عبر `AddRateLimiter` على مسارات الإرسال.
- الطلاب الجدد لا يظهرون للعامة قبل الاعتماد (`IsApproved`).
- الإدارة خلف Identity + سياسة دور `Admin`؛ HTTPS مفروض (`UseHttpsRedirection`).
- تنظيف أي HTML من ملفات md قبل العرض (Markdig يُخرج آمنًا افتراضيًا).
- **تنبيه حزمة:** حزمة `Microsoft.EntityFrameworkCore.Sqlite` تجلب `SQLitePCLRaw.lib.e_sqlite3 2.1.11` ذات ثغرة (NU1903). أضف مرجعًا مباشرًا لنسخة مُصحَّحة من `SQLitePCLRaw.bundle_e_sqlite3` (≥ 2.1.12) في مشروع Web لتجاوز النسخة المعطوبة، أو الجمها مؤقتًا في التطوير. تختفي المشكلة جذريًا عند الانتقال إلى Npgsql في الإنتاج.

---

## 7. الإقلاع والتهيئة (Program.cs)

### 7.1 سلاسل الاتصال — `appsettings.json`
```json
{ "ConnectionStrings": { "Default": "Data Source=almahmoud.db" } }
```
الإنتاج (`appsettings.Production.json`):
```json
{ "ConnectionStrings": { "Default": "Host=localhost;Database=almahmoud;Username=almahmoud;Password=***" } }
```

### 7.2 التبديل بين SQLite و PostgreSQL
أضف حزمة `Npgsql.EntityFrameworkCore.PostgreSQL` (10.*) للنشر. في `Program.cs`:
```csharp
var cs = builder.Configuration.GetConnectionString("Default")!;
builder.Services.AddDbContextFactory<AppDbContext>(o =>
{
    if (builder.Environment.IsProduction()) o.UseNpgsql(cs);
    else o.UseSqlite(cs);
});
```
> عند الانتقال أعد توليد الهجرات لمزوّد Npgsql (احتفظ بمجموعتي هجرات منفصلتين أو ابدأ هجرة PG نظيفة).

### 7.3 بقية `Program.cs`
```csharp
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddDbContextFactory<AppDbContext>(/* أعلاه */);
builder.Services.AddScoped<MessageService>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<FeedbackService>();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();
builder.Services.AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager();
// + إعداد Cookie authentication للوحة الإدارة

var app = builder.Build();

// هجرة + زرع مدير
using (var scope = app.Services.CreateScope())
{
    var f = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    await using var db = await f.CreateDbContextAsync();
    await db.Database.MigrateAsync();
    await SeedAdmin.RunAsync(scope.ServiceProvider); // ينشئ دور Admin + مستخدم من الإعدادات
}
// ... pipeline الافتراضي (موجود) + app.MapRazorComponents<App>()
```
بيانات المدير الأولية من `appsettings` (User Secrets محليًا، متغيرات بيئة على VPS) — لا تكتبها في الكود.

---

## 8. النشر (Ubuntu + Nginx)

1. `dotnet publish -c Release -o /var/www/almahmoud` (يبني Tailwind ضمن البناء).
2. خدمة systemd تشغّل Kestrel على `127.0.0.1:5000`.
3. Nginx reverse proxy → `proxy_pass http://127.0.0.1:5000;` مع ترويسات `Upgrade/Connection` لدعم WebSocket (Blazor Server).
4. PostgreSQL على نفس الخادم، سلسلة الاتصال عبر متغيرات بيئة.
5. شهادة TLS عبر Certbot.

---

## 9. ترتيب التنفيذ (Checklist مرقّم)

1. **[Data]** أضف Identity، حوّل `AppDbContext` إلى `IdentityDbContext`، ولّد `InitialCreate`.
2. **[Tailwind]** ضع الـ CLI، `Styles/app.tailwind.css` (القسم 4.2)، هدف MSBuild، تأكد من توليد `wwwroot/app.css`.
3. **[Shell]** عدّل `App.razor` (RTL + خطوط)، أنشئ `Shared/Layout` (MainLayout, NavMenu, Footer) و`Shared/Components` (PageHero, SectionCard, FormField)، حدّث `_Imports.razor`.
4. **[Biography]** `BiographyToc` + `BiographySection` + **مكوّن مستقل لكل فصل** في `Sections/` (النص حرفيًا من المصدر الأم `ترجمة-شيخي(1).docx`؛ راجع القسم 10) + `Biography.razor` يركّبها + scrollspy.
5. **[Home]** صفحة الرئيسية ببطاقات الروابط وزر PDF.
6. **[Asaneed]** استيراد ملفات md وعرضها.
7. **[Ijazat]** نسخ PDFs إلى `wwwroot/files/ijazat/` + `IjazaSamples` + المعرض.
8. **[Contact]** نموذج «تواصل معنا» + `MessageService` + حفظ.
9. **[Students]** إثبات التلقي (`/students/attest`) + قائمة عامة + `StudentService`.
10. **[Feedback]** إبلاغ عن خطأ + اقتراح/إفادة + `FeedbackService`، مع رابط الإبلاغ من فصول السيرة.
11. **[Admin]** Identity login + لوحة + رسائل + موافقة الشيخ على الطلاب + مراجعة الإفادات + زرع المدير.
12. **[PDF]** نسخ `ترجمة-الشيخ-المحمود.pdf` إلى `wwwroot/files/`.
13. **[Verify]** `dotnet build` نظيف، تشغيل محلي، اختبار كل مسار، ثم إعداد النشر.

---

## 10. مصدر المحتوى وتنبيهاته (مهم — للمراجعة البشرية)

**ترتيب المرجعية:**
1. **المصدر الأم** `ترجمة-شيخي(1).docx` — كل النسخ الأخرى مستخرجة منه. نثرُه **صحيح** (لا أخطاء ال/لا)؛ اعتمده حرفيًا لنص الفصول.
2. **نسخة HTML المنسّقة** — تُستعمَل **للبنية فقط** (تقسيم الـ11 فصلًا وعناوينها)؛ نصّها مُتلَف ببعض أخطاء OCR، **لا تنقل منه النص**.

**يبقى أمران للتدقيق البشري فقط — لا تُصلِحهما من تلقائك:**
- **التواريخ الهجرية** تظهر مشوّشة الأرقام حتى في المصدر الأم (مثل «2631هــ» وهو تاريخ مستحيل في المستقبل). لا يمكن عكسها آليًا بثقة. **انقلها كما هي** وضع تعليق `// TODO: تدقيق التاريخ` ليصحّحها صاحب الموقع مقابل أصله الورقي.
- **الأراجيز (الفصل 10)** في الـ docx مكتوبة داخل **جداول من عمودين** (صدر البيت / عجزه)، فتتداخل أسطرها عند الاستخراج الآلي. أعد تركيبها يدويًا من الـ docx بقراءة كل جدول (العمود الأيمن = الصدر، الأيسر = العجز) والحفاظ على ترتيب الشطور.

**القاعدة العامة:** لا تخترع تصحيحات، ولا تُحرّف أسماء الأعلام، ولا تُعِد صياغة سيرة عالم.

---

## 11. ملاحظات معمارية مُلزِمة

- **لا** ملفات `*.razor.css` ولا `style="..."` — كل الأنماط من `app.css` المركزي عبر أصناف دلالية + أدوات Tailwind.
- **خدمات لا مستودعات** — منطق العمل في `*Service`، حقن `IDbContextFactory<AppDbContext>` (لا DbContext مباشر في Blazor Server).
- **Vertical Slices** — كل ميزة مكتفية بذاتها داخل `Features/`؛ المشترك فقط في `Shared/`.
- **C# 10+**: records، file-scoped namespaces، nullable enabled، async في كل مكان.
- **محايد المزوّد**: لا SQL خاص بمزوّد في الكيانات؛ فروق SQLite/PG في `Program.cs` فقط.

---

## 12. التكامل مع موسوعة A3lam (القرار المعتمد)

**القرار:** AlMahmoude **موقع مستقل مخصَّص للشيخ المحمود فقط**. شبكة التراجم العامة (المشايخ، التلاميذ، الكتب، وتراجم السوقيين جميعًا) تعيش في **موسوعة A3lam القائمة** — لا تُبنى موسوعة ثانية هنا. روابط الأعلام في هذا الموقع **تشير إلى صفحاتهم في A3lam**.

### ما هو A3lam (للسياق)
موسوعة تراجم إسلامية عامة: `D:\Projects\Best 2026\A3lam`. مكدّس: ASP.NET Core 10 + Blazor Server + EF Core 10 + **PostgreSQL** + Identity + Serilog. واجهتها فعليًا **Bootstrap + FontAwesome** (لا Tailwind). نموذجها العلائقي جاهز: `Scholar` (اسم/كنية/لقب/نسبة/نسب/مذهب/عقيدة/مولد/وفاة/سيرة) ↔ `StudentTeacher` ↔ `Book`/`Publisher`/`BookEdition` ↔ `School` ↔ `Specialization` ↔ `Akwal`/`Evaluation`/`Media`/`Comment`/`ErrorReport`. مسار العالِم: `/scholars/{id}` (catch-all ديناميكي؛ `BaseEntity.Id` نصّي).

> **ما يُنسخ من A3lam = نموذج البيانات والعلاقات، لا الواجهة** (واجهتنا Tailwind v4 بهوية مخطوطة).

### توزيع المحتوى
- **تراجم السوقيين جميعًا → تُضاف كـ `Scholar` في A3lam** (نسبة «السوقي» + وسم/مدرسة تجمعهم؛ صفحة هبوط/تصفية اختيارية للسوقيين). لا feature في AlMahmoude لهذا.
- **الشيخ المحمود → يبقى هنا** بكامل عرضه الأدبي (11 فصلًا، أراجيز، إجازات، إثبات تلقٍّ، PDF). ويُضاف أيضًا كـ `Scholar` في A3lam كعقدة في الشبكة (مزامنة يدوية بسيطة، لا تكامل آلي الآن).

### ربط الأعلام نحو A3lam (تهيئة المرحلة الأولى)
أنشئ مكوّن `ScholarLink` يبني رابطًا خارجيًا إلى A3lam عند توفّر معرّف العالم، وإلا يعرض النص فقط (احترامًا لمن لا ترجمة موثقة له):
```razor
@inject IConfiguration Config
@* A3lamBaseUrl في appsettings، مثل https://a3lam.example.org *@
@code {
    [Parameter, EditorRequired] public string Name { get; set; } = "";
    [Parameter] public string? A3lamId { get; set; }   // معرّف العالم في A3lam
}
@if (!string.IsNullOrEmpty(A3lamId))
{
    <a href="@($"{Config["A3lamBaseUrl"]}/scholars/{A3lamId}")" target="_blank" rel="noopener">@Name</a>
}
else { @Name }
```
استعمله حول أسماء الشيوخ في `Section02_Shuyukh` وأسماء رجال الأسانيد في `/asaneed`. في المرحلة الأولى تُترَك `A3lamId` فارغة (نص فقط)؛ وتُملأ لاحقًا بعد إدخال الأعلام في A3lam — دون لمس نصوص الفصول.

### ضابط أمانة
المصدر ينبّه صراحةً على من لم تُوجد له ترجمة موثقة («حتى لا يُتوهم أن السكوت توثيق»). **من لا ترجمة له يبقى نصًا بلا رابط، ولا تُختلق له ترجمة.**
