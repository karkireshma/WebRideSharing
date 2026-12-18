using Microsoft.EntityFrameworkCore;
using WebRideSharing.Data; 
using WebRideSharing.Repositories; 
using WebRideSharing.Interface;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("server=(localdb)\\mssqllocaldb;Database=WebRidesharingDb;Trusted_connection=True;TrustServerCertificate=True;"));


builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITripRepository, TripRepository>();

builder.Services.AddControllersWithViews();


builder.Services.AddDistributedMemoryCache(); 
builder.Services.AddSession(options =>       
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseRouting();


app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
