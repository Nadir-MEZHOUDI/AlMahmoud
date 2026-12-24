# موقع ترجمة الشيخ العلامة المحمود بن محمد أالغ الأنصاري

موقع سيرة علمية (ترجمة) للشيخ العلامة المحمود بن محمد أالغ الأنصاري — عربيٌّ بالكامل، اتجاه RTL، بهوية بصرية مستوحاة من المخطوطات الإسلامية (بُنّي دافئ + ذهبي + ورق كريمي). يجمع محتوًى ثابتًا (السيرة، الأسانيد، الإجازات) ومحتوًى ديناميكيًا (تواصل، إثبات تلقٍّ، إفادات) ولوحة إدارة محمية تخضع لموافقة الشيخ قبل النشر.

> الموقع مخصَّص للشيخ المحمود وحده. شبكة التراجم العامة وتراجم السوقيين تعيش في موسوعة **A3lam** المستقلة؛ تُربَط الأعلام إليها عبر مكوّن `ScholarLink` دون بناء موسوعة ثانية هنا.

## التقنية

| الطبقة | الاختيار |
|---|---|
| الإطار | Blazor Web App — .NET 10 (InteractiveServer) |
| قاعدة البيانات | PostgreSQL عبر EF Core 10 + `IDbContextFactory<AppDbContext>` |
| الإدارة | ASP.NET Core Identity — مدير مزروع، لا تسجيل عام، `[Authorize(Roles="Admin")]` |
| التصميم | TailwindCSS v4 (standalone CLI، بدون Node) — مصدر واحد مركزي |
| البنية | Vertical Slices — مجلد `Features/` لكل ميزة |
| Markdown | Markdig (لعرض ملفات الأسانيد) |

## البنية

```
src/
├── AlMahmoud.Web/           # Blazor Web App
│   ├── Features/            # Vertical Slices — ميزة لكل مجلد
│   │   ├── Home/  Biography/  Asaneed/  Ijazat/
│   │   ├── Contact/  Students/  Feedback/  Admin/
│   ├── Shared/             # Layout + مكوّنات مشتركة فقط
│   ├── Styles/app.tailwind.css   # مصدر Tailwind الوحيد
│   ├── wwwroot/app.css           # ناتج البناء — لا يُحرَّر يدويًا
│   └── Program.cs
└── AlMahmoud.Data/         # الكيانات + AppDbContext + الهجرات
```

**الترجمة:** كل فصل مكوّن Razor مستقل في `Features/Biography/Sections/SectionNN_*.razor`، نصّه حرفيٌّ من المصدر، مُغلَّف بـ `BiographySection.razor`، وعناوينه من `BiographyToc.cs` (مصدر واحد).

## القرارات المعمارية المُلزِمة

- **تصميم مركزي موحَّد:** كل الأنماط في `app.css` عبر أصناف دلالية (`.section-card`, `.btn-primary`, `.para`, `.toc-link`…) داخل `@layer components`. ممنوع أي `*.razor.css` أو `style="..."`.
- **متن السيرة حرفي لا من DB:** نص الفصول حرفيٌّ في المكوّنات؛ التصحيحات تُطبَّق كتعديل كود متعمَّد في git، لا من لوحة الإدارة. استثناء هجين: أقسام التلاميذ تعرض `<ApprovedStudents>` من DB.
- **خدمات لا مستودعات:** منطق العمل في `*Service` يحقن `IDbContextFactory<AppDbContext>`.
- **سير المراجعة:** كل إرسالية عامة تُحفظ `ReviewStatus.Pending` ولا تظهر للعامة قبل موافقة الشيخ في لوحة الإدارة.

## التشغيل محليًّا

المتطلبات: .NET 10 SDK، PostgreSQL.

```powershell
# 1) اضبط سلسلة الاتصال (User Secrets، لا في الملفات)
#    "ConnectionStrings:Default": "Host=localhost;Port=5432;Database=almahmoud;Username=postgres;Password=..."

# 2) بناء Tailwind أثناء التطوير (مراقبة مباشرة)
cd src/AlMahmoud.Web
tools\tailwindcss.exe -i Styles/app.tailwind.css -o wwwroot/app.css --watch

# 3) التشغيل (يطبّق الهجرات ويزرع المدير عند الإقلاع)
dotnet run --project src/AlMahmoud.Web
```

> يُبنى Tailwind تلقائيًّا ضمن `dotnet build` عبر هدف MSBuild (`BeforeTargets=Build`)؛ المراقبة المباشرة للتطوير فقط.

## الهجرات

```powershell
dotnet ef migrations add <Name> --project src/AlMahmoud.Data --startup-project src/AlMahmoud.Web
dotnet ef database update      --project src/AlMahmoud.Data --startup-project src/AlMahmoud.Web
```

التطبيق يستدعي `db.Database.MigrateAsync()` عند الإقلاع.

## حساب المدير

يُزرَع مدير واحد عند الإقلاع (`SeedAdmin`) من الإعدادات — لا تسجيل عام:

```
Admin:Email     (افتراضي admin@almahmoud.local)
Admin:Password  (بلا قيمة افتراضية؛ لا يُنشأ المدير بدونها)
```

استعمل User Secrets محليًّا ومتغيرات البيئة في الإنتاج؛ لا تكتب بيانات المدير في الكود.

## النشر (Docker)

`Dockerfile` متعدد المراحل يجلب Tailwind CLI (linux-x64) ويبنيه قبل `dotnet publish`. الخدمة تعمل خلف Nginx على VPS:

```powershell
docker compose up -d --build
```

يستمع التطبيق على `8080` داخل الحاوية (منشور على `127.0.0.1:8088`). الإعدادات الحساسة (سلسلة الاتصال، بيانات المدير) تُقرأ من `.env` بجوار `docker-compose.yml` على الخادم، ومحليًّا من User Secrets (`ConnectionStrings:Default`).

## نظام الألوان (لوحة المخطوطة)

`paper #f7f1e6` · `ink #23170f` · `brand #5a351f` · `gold #c6a16b` · `line #d9c29c`
الخطوط: **Noto Sans Arabic** (المتن) · **Reem Kufi** (العناوين). تُحمَّل من Google Fonts CDN عبر `<link>` في `App.razor`.

## مزيد من التفاصيل

الخطة الكاملة والقرارات المعمارية في [IMPLEMENTATION_PLAN.md](IMPLEMENTATION_PLAN.md)، وقواعد المشروع في [CLAUDE.md](CLAUDE.md).