# السجل (العربية)

## 2023-10-11
- ترقية المجموعة إلى .NET MAUI 7.0.96 وتحديث حزمتَي CommunityToolkit.Maui 5.2.0 وCommunityToolkit.Mvvm 8.2.0.
- توسيع واجهة Minimal API لدعم TypedResults والتحقق وOutputCache وRateLimiter ومسارات CRUD كاملة للسطور `/invoices/{invoiceId}/details`.
- تعزيز مستودع الذاكرة لمعالجة CRUD للتفاصيل مع الحفاظ على الطوابع الزمنية وإعادة احتساب الإجمالي تلقائياً.
- تحسين محرر الفواتير في Blazor بإجراءات وقائية على اختيار العميل والتفاصيل، مع تحديث الوثائق والمحفظة.

## 2022-11-08
- ترقية BillingSuite إلى .NET 7 / MAUI 7.0.49 مع CommunityToolkit.Maui 2.0.0 وCommunityToolkit.Mvvm 8.0.0.
- استخراج النواة المشتركة إلى `BillingSuite.Domain` (نماذج، بيانات تجريبية، مستودع في الذاكرة).
- إضافة المشاريع المرافقة: واجهة Minimal API، تطبيق Blazor Server، أداة سطر أوامر .NET 7 وعميل WPF المكتبي.
- تحديث الوثائق متعددة اللغات ومواد المحفظة وفق القدرات الجديدة.

## 2022-06-02
- إنشاء حل BillingSuite .NET MAUI 6 مع دعم Android وiOS وMacCatalyst وWindows.
- توفير كامل لمسارات CRUD (العملاء، المنتجات، الفواتير، التفاصيل) مع تخزين SQLite محلي وبيانات تجريبية.
- اعتماد أنماط MAUI 2022: Shell، وCommunityToolkit.Mvvm، وحقن الاعتمادية والخدمات المشتركة.
