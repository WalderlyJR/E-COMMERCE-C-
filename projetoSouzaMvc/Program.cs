using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using ProjetoSouzaMvc.Data;
using ProjetoSouzaMvc.Repository;

var builder = WebApplication.CreateBuilder(args);

// DbContext para os iphones
builder.Services.AddDbContext<IphoneContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultDatabase"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultDatabase"))
    )
);

builder.Services.AddScoped<IIphoneRepository, IphoneRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
