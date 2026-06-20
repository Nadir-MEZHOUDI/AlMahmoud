# خطة تحسين الظهور (SEO + AEO/GEO) — موقع ترجمة الشيخ المحمود

> هدف مزدوج: **للبشر** (محرّكات البحث التقليدية + قارئ بشري) و**للذكاء الاصطناعي** (GPTBot, ClaudeBot, PerplexityBot, Google‑Extended… أي محرّك توليدي يقرأ الصفحة ليجيب عنها).
> الموقع عربيّ RTL، Blazor Web App (.NET 10، InteractiveServer)، محتوى السيرة حرفيّ في مكوّنات. لا نغيّر المتن — نضيف طبقة بيانات وصفية وبنية حول المحتوى القائم.

---

## 0) تشخيص الوضع الحالي (ما هو ناقص الآن)

| العنصر | الحالة | الملف |
|---|---|---|
| `lang="ar" dir="rtl"` | ✅ موجود | [App.razor](src/AlMahmoud.Web/Components/App.razor) |
| `<PageTitle>` لكل صفحة | ✅ موجود | كل صفحة |
| `meta description` لكل صفحة | ❌ مفقود | — |
| `link rel=canonical` | ❌ مفقود | — |
| Open Graph / Twitter Card | ❌ مفقود | — |
| JSON‑LD (Schema.org) | ❌ مفقود | — |
| `robots.txt` | ❌ مفقود | wwwroot |
| `sitemap.xml` | ❌ مفقود | wwwroot/endpoint |
| `llms.txt` (دليل المحتوى للـ AI) | ❌ مفقود | wwwroot |
| favicon / أيقونات / `theme-color` | ❌ مفقود | wwwroot + head |
| خطوط Google غير حاجبة للعرض | ⚠️ حاجبة (render‑blocking) | App.razor:8‑10 |
| استراتيجية العرض لصفحات المحتوى | ⚠️ InteractiveServer للكل | [Routes.razor](src/AlMahmoud.Web/Components/Routes.razor) |
| صفحة الإدارة محجوبة عن الفهرسة | ❌ لا قاعدة | `/admin/*` |

> ملاحظة مهمة: Blazor InteractiveServer **يُصيّر HTML من الخادم في أول طلب (prerender)**، فالمحتوى موجود في مصدر الصفحة ويُقرأ من الزواحف وزواحف الـ AI (التي غالبًا لا تنفّذ JS ولا SignalR). إذًا الأساس سليم؛ ينقص الـ **metadata** والبنية حوله.

---

## 1) الأساس التقني (Technical SEO) — أولوية قصوى

### 1.1 إعداد `BaseUrl` مركزي
- أضف إلى [appsettings.json](src/AlMahmoud.Web/appsettings.json):
  ```json
  "Site": { "BaseUrl": "https://almahmoud.example", "Name": "ترجمة الشيخ المحمود بن محمد ألاغ الأنصاري" }
  ```
- يُحقَن في مكوّن `SeoHead` ويُستعمَل في canonical وOG وsitemap وJSON‑LD. مصدر واحد للحقيقة.

### 1.2 مكوّن `SeoHead` قابل لإعادة الاستخدام (المفتاح الأساسي)
أنشئ `Shared/Components/SeoHead.razor` يُستدعى في كل صفحة عامة عبر `<HeadContent>`:
```razor
@inject IConfiguration Config
@inject NavigationManager Nav
<PageTitle>@Title — @SiteName</PageTitle>
<HeadContent>
  <meta name="description" content="@Description" />
  <link rel="canonical" href="@CanonicalUrl" />
  <meta property="og:type" content="@OgType" />
  <meta property="og:title" content="@Title" />
  <meta property="og:description" content="@Description" />
  <meta property="og:url" content="@CanonicalUrl" />
  <meta property="og:site_name" content="@SiteName" />
  <meta property="og:locale" content="ar_AR" />
  <meta property="og:image" content="@AbsoluteImage" />
  <meta name="twitter:card" content="summary_large_image" />
  @if (NoIndex) { <meta name="robots" content="noindex,follow" /> }
  @if (JsonLd is not null) { <script type="application/ld+json">@((MarkupString)JsonLd)</script> }
</HeadContent>
```
يأخذ `Title`, `Description`, `OgType`, `Image?`, `NoIndex`, `JsonLd?` كـ Parameters.
كل صفحة عامة تستبدل `<PageTitle>` الحالي باستدعاء `<SeoHead .../>` مع وصف فريد (انظر §3).

### 1.3 `robots.txt` (ثابت في wwwroot)
```
User-agent: *
Allow: /
Disallow: /admin
Disallow: /admin/

# زواحف الذكاء الاصطناعي — مسموح صراحةً (نريد أن نُقتبَس)
User-agent: GPTBot
Allow: /
User-agent: ClaudeBot
Allow: /
User-agent: PerplexityBot
Allow: /
User-agent: Google-Extended
Allow: /

Sitemap: https://almahmoud.example/sitemap.xml
```
> قرار سياسي: نسمح لزواحف الـ AI لأن غاية الموقع **النشر والتوثيق**؛ الظهور في إجابات ChatGPT/Claude/Perplexity مكسب لا خسارة.

### 1.4 `sitemap.xml` — نقطة نهاية ديناميكية (مولّدة)
أضف minimal API endpoint في [Program.cs](src/AlMahmoud.Web/Program.cs) تبني الـ sitemap من قائمة المسارات العامة + فصول السيرة (`#anchors` لا تُدرَج، لكن `/biography` يُدرَج). يضمن تحديثًا تلقائيًا.
```csharp
app.MapGet("/sitemap.xml", (IConfiguration cfg) => { /* يبني XML من قائمة الصفحات */ })
   .WithMetadata(); // text/xml
```
الصفحات العامة: `/`, `/biography`, `/asaneed`, `/ijazat`, `/students`, `/students/attest`, `/feedback/error`, `/feedback/suggest`, `/contact`.

### 1.5 حجب `/admin` عن الفهرسة
- `robots.txt` (أعلاه) + `<meta robots noindex>` عبر `SeoHead NoIndex="true"` في [AdminLayout.razor](src/AlMahmoud.Web/Features/Admin/AdminLayout.razor).

---

## 2) البيانات المنظَّمة JSON‑LD (الأهم للبشر وللـ AI معًا)

Schema.org يجعل المحتوى **مفهومًا آليًا** — يغذّي Rich Results في Google وKnowledge Graph وإجابات الـ LLM. لكل نوع صفحة سكيمة:

### 2.1 على كل الصفحات (في App.razor head، مرة واحدة)
- **`WebSite`** + `inLanguage: "ar"` + `potentialAction: SearchAction` (إن أضفنا بحثًا لاحقًا).
- **`Organization`** أو `ProfilePage` للموقع نفسه.

### 2.2 الصفحة الرئيسية + الترجمة → **`Person`** (الشيخ) — أثمن سكيمة
```json
{
  "@context": "https://schema.org",
  "@type": "Person",
  "name": "المحمود بن محمد ألاغ الأنصاري",
  "honorificPrefix": "الشيخ العلامة",
  "description": "عالم سوقيّ أنصاري؛ مسند مقرئ، له شيوخ وإجازات وتلاميذ في القبائل والأمصار ومؤلفات وأراجيز.",
  "jobTitle": "عالم، مقرئ، مسنِد",
  "knowsAbout": ["القراءات العشر","رواية الحديث","الفقه المالكي","الإسناد"],
  "nationality": "أنصاري سوقي",
  "url": "https://almahmoud.example/biography",
  "sameAs": ["{A3lamBaseUrl}/scholars/{id}"]  // عند إدخال العَلَم في A3lam
}
```
> `sameAs` يربط هوية الشيخ بصفحته في موسوعة A3lam — تماسك هوية عبر المواقع، إشارة قوية للـ AI.

### 2.3 صفحة الترجمة → **`Article`/`Book`** + **`BreadcrumbList`**
- `Article` بـ `about` يشير إلى كائن `Person` أعلاه، `inLanguage: ar`، `author`/`publisher` = الموقع.
- `hasPart`: كل فصل من فصول السيرة كـ `Chapter`/`CreativeWork` (من [BiographyToc.cs](src/AlMahmoud.Web/Features/Biography/BiographyToc.cs) — مصدر واحد، نولّد السكيمة منه).

### 2.4 الإجازات والأسانيد → `CreativeWork` / `Collection`
- صفحة [Ijazat.razor](src/AlMahmoud.Web/Features/Ijazat/Ijazat.razor): كل إجازة `CreativeWork` مع `encodingFormat: application/pdf` ورابط الملف.

### 2.5 صفحات النماذج (تواصل/إبلاغ/اقتراح) → `ContactPage` / `WebPage`
- بسيطة، تكفيها `WebPage` + breadcrumb. غالبًا `noindex` لصفحات النماذج إن لم نُرِد فهرستها (قرار).

> **التنفيذ:** ابنِ `SeoSchema.cs` (helper ثابت) يولّد JSON‑LD من البيانات (BiographyToc, قائمة الإجازات) لتفادي JSON يدوي هشّ. سلسلة تُمرَّر إلى `SeoHead JsonLd=...`.

---

## 3) خريطة العناوين والأوصاف لكل صفحة (Title + Meta Description فريدة)

| المسار | Title | Description (≤ 160 محرفًا، فريد، يحوي كلمات مفتاحية) |
|---|---|---|
| `/` | ترجمة الشيخ العلامة المحمود بن محمد ألاغ الأنصاري | سيرة علمية موثّقة للشيخ المحمود الأنصاري السوقي: نشأته وشيوخه وإجازاته وتلاميذه ومؤلفاته وأراجيزه، منقولة من مصادرها معتمدًا نصها حرفيًا. |
| `/biography` | الترجمة — السيرة العلمية في أحد عشر فصلًا | السيرة الكاملة للشيخ المحمود: النشأة، الشيوخ، المشيخة، تلاميذه في القبائل والنيجر والسعودية ومصر، مؤلفاته وأراجيزه وحجّه. |
| `/asaneed` | أسانيد الشيخ المحمود وإجازاته | مراجع أسانيد الشيخ المحمود الأنصاري في القراءات ورواية الحديث، وإجازاته العلمية وتراجم مشايخه. |
| `/ijazat` | إجازات الشيخ المحمود العلمية | نماذج وصور من إجازات الشيخ المحمود في القراءات العشر ورواية الحديث والفقه، بصيغها الأصلية. |
| `/students` | تلاميذ الشيخ المحمود — من أثبت تلقّيه | قائمة من أثبت تلقّيه عن الشيخ المحمود واعتُمد اسمه بعد المراجعة، توثيقًا للإسناد. |
| `/students/attest` | إثبات التلقي عن الشيخ المحمود | أرسل طلب إثبات تلقّيك عن الشيخ المحمود للمراجعة والاعتماد في الترجمة. |
| `/contact` | تواصل مع موقع ترجمة الشيخ المحمود | راسلنا لأي استفسار أو ملاحظة أو تصويب حول ترجمة الشيخ المحمود الأنصاري. |

> القاعدة: كل وصف **فريد**، يبدأ بالأهم، يذكر «الشيخ المحمود» + سياقًا (السوقي/الأنصاري) لأنه الكلمة المفتاحية الأساسية، بلا حشو.

---

## 4) تحسين للذكاء الاصطناعي (AEO / GEO) — تحديدًا

زواحف الـ LLM تكافئ المحتوى **الواضح، المُبنّى، القابل للاقتباس**. خطوات تجعل الموقع المرجع الذي تُقتبَس منه إجابات «من هو الشيخ المحمود؟»:

### 4.1 `llms.txt` في الجذر (wwwroot/llms.txt)
ملف Markdown يلخّص الموقع وروابطه للـ AI — معيار صاعد:
```markdown
# ترجمة الشيخ العلامة المحمود بن محمد ألاغ الأنصاري

> موقع توثيقي عربي للسيرة العلمية للشيخ المحمود الأنصاري السوقي: شيوخه، إجازاته، أسانيده، تلاميذه، مؤلفاته، أراجيزه. النص معتمد حرفيًا من مصادره.

## الصفحات الأساسية
- [الترجمة الكاملة](/biography): السيرة في 11 فصلًا.
- [الأسانيد](/asaneed): أسانيد الشيخ وإجازاته.
- [الإجازات](/ijazat): نماذج الإجازات العلمية.
- [التلاميذ](/students): من أثبت تلقّيه.

## ملاحظات
- التواريخ الهجرية قيد التدقيق البشري؛ لا تُعتمَد الأرقام المشوّشة.
```

### 4.2 بنية محتوى صديقة للاقتباس
- **فقرة افتتاحية تعريفية** أعلى [Biography.razor](src/AlMahmoud.Web/Features/Biography/Biography.razor) تجيب مباشرة «من هو؟ متى؟ أين؟ بماذا اشتهر؟» في 2‑3 جمل — هذا ما يقتبسه الـ AI كـ «جواب».
- **عناوين دلالية صحيحة**: `h1` واحد لكل صفحة (موجود)، فصول بـ `h2`، فروع بـ `h3` — تحقّق أن [BiographySection.razor](src/AlMahmoud.Web/Features/Biography/BiographySection.razor) يخرج تسلسلًا صحيحًا.
- **قائمة الأسئلة الشائعة (FAQPage schema)** اختيارية في الرئيسية: «من هو الشيخ المحمود؟»، «أين درس؟»، «ما إجازاته؟» — تظهر في Rich Results وتُقتبَس مباشرة.

### 4.3 وصول الزواحف للمحتوى دون JS
- لأن المتن **حرفيّ ومُصيّر من الخادم**، تأكّد أن صفحات المحتوى (`/biography`, `/asaneed`, `/ijazat`, `/students`) تُصدَّر بـ **Static SSR** أو على الأقل أن الـ prerender يحوي المتن كاملًا (انظر §6) — حتى يُقرأ بلا SignalR.

---

## 5) العربية وRTL والتدويل

- ✅ `lang="ar" dir="rtl"` على `<html>`.
- أضف على فقرات المتن `lang="ar"` ضمنيًا (موروث) — كافٍ.
- **النصوص بلغات أخرى** (أسماء أعجمية للأماكن: النيجر…) تبقى عربية، لا حاجة لـ hreflang ما دام الموقع أحادي اللغة.
- لا تضف hreflang إلا إن أُنشئت نسخة بلغة ثانية لاحقًا.
- تأكّد أن slugs/anchors في [BiographyToc.cs](src/AlMahmoud.Web/Features/Biography/BiographyToc.cs) لاتينية أو مرمَّزة بثبات (لروابط `#fragment` مشتركة في sitemap والاقتباس).

---

## 6) الأداء وCore Web Vitals (عامل ترتيب مباشر + تجربة بشرية)

### 6.1 الخطوط — أصلح الحجب (App.razor:8‑10)
- المشكلة: ثلاثة طلبات Google Fonts حاجبة للعرض، وأسماء خطوط (Amiri/Reem Kufi) لا تطابق ما في CLAUDE.md (Noto Naskh/Kufi/Nastaliq). راجع التطابق.
- الحل: `&display=swap` (موجود) + **استضافة الخطوط ذاتيًا** في wwwroot/fonts مع `@font-face` و`font-display: swap` و`preload` للوزن الأساسي فقط. يزيل اعتماد طرف ثالث ويُسرّع LCP.

### 6.2 استراتيجية العرض (مهم لـ SEO والأداء)
- حاليًا **InteractiveServer على كل التطبيق** ([Routes.razor](src/AlMahmoud.Web/Components/Routes.razor) + App.razor:16). صفحات المحتوى (الرئيسية، الترجمة، الأسانيد، الإجازات، قائمة التلاميذ) **لا تحتاج تفاعلًا**.
- التوصية: اجعل العرض **per‑component**: صفحات المحتوى **Static SSR** (أسرع، بلا SignalR، أمثل للزواحف)، والتفاعل (النماذج، لوحة الإدارة) `@rendermode="InteractiveServer"` على المكوّن وحده. يخفّض زمن التفاعل ويزيل اتصال WebSocket من صفحات لا تحتاجه.

### 6.3 الصور والـ PDF
- favicon + أيقونة OG (1200×630) بهوية المخطوطة.
- روابط PDF (الترجمة الكاملة، الإجازات): أضف `rel`/سمات وصفية، وفكّر في صفحة هبوط HTML لكل إجازة بدل PDF مباشر (الـ PDF يُفهرَس لكنه أضعف من HTML للـ AEO).

---

## 7) القياس والمتابعة

- **Google Search Console**: تحقّق الملكية (DNS أو ملف)، أرسل sitemap، راقب فهرسة الصفحات والكلمات.
- **Bing Webmaster Tools** (يغذّي أيضًا نتائج بعض أدوات الـ AI).
- تحليلات خفيفة محترمة للخصوصية (Plausible/خادم ذاتي) بدل Google Analytics الثقيل — يحافظ على الأداء.
- مراجعة دورية لسجلّات الخادم لرصد زواحف الـ AI (GPTBot/ClaudeBot) والتأكّد من وصولها.

---

## 8) الربط مع A3lam (Off‑page داخلي)

- مكوّن `ScholarLink` (المذكور في CLAUDE.md) يُخرج روابط `sameAs`/خارجية إلى `/scholars/{id}` في A3lam.
- **تبادل**: صفحة الشيخ في A3lam تشير `sameAs` إلى هذا الموقع — يبني سلطة موضوعية (topical authority) متبادلة حول الشيخ والسوقيين.

---

## 9) خطة التنفيذ على مراحل (Checklist مرتّب بالأولوية)

**المرحلة 1 — الأساس (أعلى أثر، أقل جهد):**
- [ ] `Site:BaseUrl` + `Site:Name` في appsettings.json.
- [ ] مكوّن `Shared/Components/SeoHead.razor`.
- [ ] استبدال `<PageTitle>` بـ `<SeoHead>` + وصف فريد في كل صفحة عامة (§3).
- [ ] `robots.txt` ثابت في wwwroot (§1.3).
- [ ] endpoint `sitemap.xml` في Program.cs (§1.4).
- [ ] `noindex` على `/admin/*`.

**المرحلة 2 — البيانات المنظَّمة وAI:**
- [ ] `SeoSchema.cs` يولّد JSON‑LD (Person + Article + BreadcrumbList + WebSite).
- [ ] تمرير JSON‑LD عبر `SeoHead` في الرئيسية والترجمة والإجازات.
- [ ] `llms.txt` في wwwroot (§4.1).
- [ ] فقرة افتتاحية تعريفية أعلى الترجمة (§4.2).

**المرحلة 3 — الأداء والصقل:**
- [ ] استضافة الخطوط ذاتيًا + preload + إزالة الحجب (§6.1).
- [ ] نقل صفحات المحتوى إلى Static SSR والتفاعل per‑component (§6.2).
- [ ] favicon + أيقونة OG + theme‑color.
- [ ] (اختياري) FAQPage schema في الرئيسية.

**المرحلة 4 — قياس وربط:**
- [ ] Search Console + Bing + sitemap مُرسَل.
- [ ] تحليلات خفيفة.
- [ ] `ScholarLink` + `sameAs` متبادل مع A3lam.

---

## 10) محاذير (لا تفعل)

- ❌ لا تغيّر متن السيرة لأجل كلمات مفتاحية — المتن حرفيّ معتمَد (CLAUDE.md).
- ❌ لا تُصلِح التواريخ الهجرية المشوّشة في الـ metadata؛ لا تضعها في JSON‑LD أصلًا حتى تُدقَّق بشريًا.
- ❌ لا `*.razor.css` ولا `style="..."` — الأنماط مركزية في app.css (قرار معماري).
- ❌ لا تُخفِ نصًّا للزواحف (cloaking) ولا تحشُ كلمات — يضر الترتيب وغير لائق بمحتوى علمي.
