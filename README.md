# پنل مدیریت رسانه

برنامهٔ دسکتاپ مدیریت محتوا، تولید و انتشار با C#، .NET 9، WPF و SQLite.

## وضعیت رابط کاربری

پوستهٔ جدید WPF شامل داشبورد آماری و فعالیت‌های اخیر است. صفحه‌های عملیاتی فعلی
برای حفظ قابلیت‌های موجود از گزینهٔ «بازکردن محیط فعلی» در دسترس هستند و در
مرحله‌های بعدی می‌توان آن‌ها را به WPF منتقل کرد.

## اجرا

پروژه را با .NET 9 SDK روی Windows باز و اجرا کنید:

```text
dotnet run --project ChanelReports.csproj
```

در Linux برای بررسی build ویندوزی می‌توان از
`dotnet build ChanelReports.csproj -p:EnableWindowsTargeting=true` استفاده کرد؛
برنامهٔ WinForms/WPF در Linux قابل اجرا نیست.