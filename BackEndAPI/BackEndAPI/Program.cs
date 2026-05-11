using BackEndAPI.Interfaces;
using BackEndAPI.Services;

var builder = WebApplication.CreateBuilder(args);
// mảng lưu OTP tạm thời (thay vì dùng DB, nhưng sau này sẽ chuyển sang Redis hoặc DB)
builder.Services.AddMemoryCache();

// Add services to the container.
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddHttpClient<IDictionaryService, DictionaryService>();
builder.Services.AddScoped<IEmailService, EmailService>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
