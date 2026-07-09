using GestorVentasSite.Services;

var builder = WebApplication.CreateBuilder(args);

// Inyectar URL base
var apiBaseUrl = builder.Configuration.GetValue<string>("Settings:BaseUrl");

builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    if (!string.IsNullOrEmpty(apiBaseUrl))
    {
        client.BaseAddress = new Uri(apiBaseUrl);
    }
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=LoginView}/{id?}")
    .WithStaticAssets();


app.Run();
