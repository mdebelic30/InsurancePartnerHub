using InsurancePartnerHub.Data;
using InsurancePartnerHub.Services;
using Microsoft.Data.SqlClient;
using System.Data;

internal class Program
{
    private static void Main(string[] args)
    {
  var builder = WebApplication.CreateBuilder(args);

//WEB ROOT
builder.WebHost.UseWebRoot("wwwroot");

builder.Services.AddControllersWithViews();

        builder.Services.AddScoped<IDbConnection>(sp =>
        new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<IPartnerRepository, PartnerRepository>();
        builder.Services.AddScoped<IPolicyRepository, PolicyRepository>();

        builder.Services.AddScoped<IPartnerService, PartnerService>();
        builder.Services.AddScoped<IPolicyService, PolicyService>();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }
        
        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Partner}/{action=Index}/{id?}");

        app.MapControllerRoute(
        name: "delete",
        pattern: "{controller=Partner}/{action=Delete}/{id?}");

        app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Partner}/{action=Index}/{id?}");

        app.Run();
    }
}