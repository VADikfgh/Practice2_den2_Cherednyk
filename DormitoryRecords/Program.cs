// Створює будівельник вебзастосунку з аргументами командного рядка, конфігурацією та логуванням.
var builder = WebApplication.CreateBuilder(args);

// Реєструє сервіси Razor Pages у контейнері залежностей (DI).
builder.Services.AddRazorPages();

// Будує екземпляр вебзастосунку WebApplication на основі заданих сервісів і конфігурації.
var app = builder.Build();

// Якщо середовище не Development, підключає глобальний обробник помилок і HSTS для безпеки HTTPS.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Перенаправляє HTTP-запити на HTTPS.
app.UseHttpsRedirection();
// Перенаправляє HTTP-запити на HTTPS.
app.UseHttpsRedirection();

// Дозволяє віддавати статичні файли з папки wwwroot.
app.UseStaticFiles();

// Власний middleware: заміряє час і записує в журнал метод, шлях, статус-код та тривалість запиту.
app.Use(async (context, next) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    await next(context);
    sw.Stop();
    app.Logger.LogInformation("{Method} {Path} -> {Status} ({Ms} мс)",
        context.Request.Method,
        context.Request.Path,
        context.Response.StatusCode,
        sw.ElapsedMilliseconds);
});

// Вмикає маршрутизацію запитів.
app.UseRouting();

// Вмикає middleware авторизації.
app.UseAuthorization();

// Реєструє статичні ресурси та кінцеві точки Razor Pages.
app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

// Додає тестову кінцеву точку GET /ping без окремої Razor-сторінки.
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}");

// Запускає вебсервер Kestrel і починає очікування вхідних запитів.
app.Run();