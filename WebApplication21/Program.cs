var builder = WebApplication.CreateBuilder(args);

// Подключаем MVC (контроллеры + представления)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Перенаправление на https отключено — работаем по http
// app.UseHttpsRedirection();

// Отдача статических файлов из wwwroot
app.UseStaticFiles();

app.UseRouting();

// Маршрут по умолчанию: /Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
