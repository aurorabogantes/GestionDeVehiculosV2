
using GestionDePersonas.UI;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.
builder.Services.AddControllersWithViews();


var vehiculosApiConfig = builder.Configuration.GetSection("VehiculosApi");
var urlBase = vehiculosApiConfig.GetValue<string>("BaseUrl");
var apiKey = vehiculosApiConfig.GetValue<string>("ApiKey");
builder.Services.AddHttpClient("VehiculosApi", client =>
{
    client.BaseAddress = new Uri(urlBase);
    client.DefaultRequestHeaders.Add("X-API-KEY", apiKey);
});

builder.Services.AddScoped<ServicioApi>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=GestionDeVehiculos}/{action=Index}/{id?}");

app.Run();
