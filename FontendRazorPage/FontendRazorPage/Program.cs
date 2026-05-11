// Program.cs
using FontendRazorPage.Core.Services;
using System.Collections;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký Razor Pages
builder.Services.AddRazorPages()
    .AddRazorPagesOptions(options =>
    {
        // Tùy chỉnh route nếu bạn muốn folder lồng nhau sâu hơn
        options.Conventions.AddPageRoute("/Features/Auth/Register/Index", "");
        options.Conventions.AddPageRoute("/Features/Auth/Login/Index", "/login");
        options.Conventions.AddPageRoute("/Features/Auth/Register/Index", "/register");
        options.Conventions.AddPageRoute("/Features/Dictionary/Index", "/Dictionary");
    });

// Đăng ký Service gọi API (Tương tự DI trong Angular)
builder.Services.AddHttpClient<AuthService>();
builder.Services.AddHttpClient<DictionaryService>();
//    client =>
//{
//    client.BaseAddress = new Uri("https://localhost:7289"); // URL Backend API
//});

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.Run();