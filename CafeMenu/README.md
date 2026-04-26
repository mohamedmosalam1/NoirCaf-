# ☕ Noir Café — منيو إلكتروني احترافي

موقع منيو لكافيه مبني بـ ASP.NET Core 8 + Bootstrap 5 بتصميم داكن فاخر.

---

## 🗂️ هيكل المشروع

```
CafeMenu/
├── Controllers/
│   └── HomeController.cs       ← بيانات المنيو والمنطق
├── Models/
│   └── MenuItem.cs             ← نماذج البيانات
├── Views/
│   ├── Home/
│   │   └── Index.cshtml        ← صفحة المنيو الرئيسية
│   ├── Shared/
│   │   └── _Layout.cshtml      ← القالب العام
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css            ← تصميم Dark Theme
│   └── js/
│       └── site.js             ← تفاعلات JavaScript
├── Program.cs                  ← نقطة الدخول
├── CafeMenu.csproj
├── appsettings.json
└── .gitignore
```

---

## ✅ المتطلبات

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- أي محرر: Visual Studio 2022 أو VS Code

---

## 🚀 تشغيل المشروع

### الطريقة الأولى: Command Line

```bash
# 1. استنساخ أو نزّل المشروع
git clone https://github.com/username/CafeMenu.git
cd CafeMenu

# 2. استعادة الحزم
dotnet restore

# 3. تشغيل المشروع
dotnet run

# 4. افتح المتصفح على
# https://localhost:5001
# أو http://localhost:5000
```

### الطريقة الثانية: Visual Studio

1. افتح ملف `CafeMenu.csproj`
2. اضغط `F5` أو زر Run ▶️

---

## 📦 رفع المشروع على GitHub

```bash
# 1. داخل مجلد المشروع
cd CafeMenu

# 2. تهيئة Git
git init

# 3. إضافة الملفات
git add .

# 4. أول commit
git commit -m "feat: Noir Café menu website initial commit"

# 5. ربط مع GitHub (غيّر الرابط)
git remote add origin https://github.com/username/CafeMenu.git

# 6. رفع الكود
git push -u origin main
```

### إنشاء Repository على GitHub:
1. اذهب إلى [github.com/new](https://github.com/new)
2. اسم الـ repo: `CafeMenu`
3. اضغط **Create repository**
4. اتبع الأوامر أعلاه

---

## ✨ المميزات

| الميزة | التفاصيل |
|--------|----------|
| 🎨 Dark Theme | ألوان داكنة فاخرة بلمسات ذهبية |
| 📱 Responsive | يعمل على موبايل وتابلت وديسكتوب |
| ☕ مشروبات ساخنة | 8 أصناف: إسبريسو، كابتشينو، موكا... |
| ❄️ مشروبات باردة | 8 أصناف: كولد برو، فرابتشينو، ماتشا... |
| ✨ مشروبات مميزة | 4 أصناف حصرية |
| 🏷️ Badges | Best Seller / New / Trending |
| 🖼️ صور حقيقية | من Unsplash بجودة عالية |
| ⚡ Animations | تأثيرات سلسة عند التمرير والتحويم |
| 📌 Sticky Nav | قائمة التصنيفات تثبت عند التمرير |

---

## 🛠️ تخصيص المنيو

لإضافة أو تعديل منتج، افتح `Controllers/HomeController.cs`:

```csharp
new MenuItem {
    Id = 21,
    Name = "Vanilla Latte",
    NameAr = "لاتيه فانيلا",
    Description = "Rich espresso with vanilla syrup",
    Price = 30,
    ImageUrl = "https://...",
    Category = "hot",  // hot / cold / specialty
    IsFeatured = true,
    Badge = "New"
}
```

---

## 📄 الترخيص

MIT License — حر الاستخدام للمشاريع الشخصية والتجارية.
