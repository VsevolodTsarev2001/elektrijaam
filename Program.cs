using elektrijaam.Data;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS (dev)
builder.Services.AddCors(p => p.AddDefaultPolicy(b => b
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod()
));

// 🔧 HttpClient -> reqres.in без прокси + «как браузер»
builder.Services.AddHttpClient("reqres", c =>
{
    c.BaseAddress = new Uri("https://reqres.in/api/"); // важен завершающий /
    // Максимально типичный браузерный набор заголовков
    c.DefaultRequestHeaders.UserAgent.ParseAdd(
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) " +
        "AppleWebKit/537.36 (KHTML, like Gecko) " +
        "Chrome/129.0.0.0 Safari/537.36");
    c.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
    c.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("text/plain"));
    c.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("*/*"));
    c.DefaultRequestHeaders.Referrer = new Uri("https://reqres.in/");
    c.DefaultRequestHeaders.Add("X-Requested-With", "XMLHttpRequest");
})
.ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
{
    UseProxy = false,                     // жёстко игнорируем системный прокси
    AutomaticDecompression = DecompressionMethods.All
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
