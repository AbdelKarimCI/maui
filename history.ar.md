# السجل (العربية)

## 2023-11-23
- ترقية جميع المشاريع إلى .NET 8 و MAUI 8.0.3 مع تحديث CommunityToolkit.Maui 6.0.0 ودعم سيناريوهات C# 12.
- إضافة خدمة الخلفية `BillingSuite.Worker` المبنية على BackgroundService و TimeProvider و PeriodicTimer لإرسال تذكيرات الفواتير مسبقًا.
- توفير مسار `/health` في واجهة الـ Minimal API لتسهيل مراقبة الحالة في الإنتاج.
- تحديث بيانات العينة (تعابير المجموعات في C# 12، توحيد ASCII) وتحسين المجال المشترك.
- مزامنة الوثائق متعددة اللغات وملفات المحفظة لعرض إصدار .NET 8.

## 2023-10-11
- الترقية إلى .NET MAUI 7.0.96 وتحديث CommunityToolkit.Maui 5.2.0 و CommunityToolkit.Mvvm 8.2.0.
- تعزيز الـ Minimal API باستخدام TypedResults والتحقق و OutputCache و RateLimiter وعمليات CRUD مفصلة لمسار `/invoices/{invoiceId}/details`.
- تحسين المستودع الموجود في الذاكرة لدعم CRUD لعناصر الفاتورة والحفاظ على الطوابع الزمنية وحساب الإجمالي تلقائيًا.
- تقوية محرر Blazor بالتحقق من العميل ورسائل الخطأ، مع تحديث الوثائق متعددة اللغات وملفات المحفظة.

## 2022-11-08
- ترقية BillingSuite إلى .NET 7 / MAUI 7.0.49 مع CommunityToolkit.Maui 2.0.0 و CommunityToolkit.Mvvm 8.0.0.
- استخراج النواة المشتركة داخل `BillingSuite.Domain` (النماذج، بيانات العينة، المستودع داخل الذاكرة).
- إضافة مشاريع مرافقة: Minimal API، وواجهة Blazor Server، وأداة سطر أوامر .NET 7، وعميل WPF لسطح المكتب.
- تحديث الوثائق متعددة اللغات وملفات المحفظة لدعم الإمكانات الجديدة.

## 2022-06-02
- إطلاق حل BillingSuite .NET MAUI 6 مع دعم Android و iOS و MacCatalyst و Windows.
- توفير مسارات CRUD كاملة (العملاء، المنتجات، الفواتير، تفاصيل الفواتير) اعتمادًا على SQLite محلي وبيانات تجريبية.
- اعتماد أنماط MAUI لعام 2022: Shell، و CommunityToolkit.Mvvm، وحقن الاعتمادية والخدمات المشتركة.
