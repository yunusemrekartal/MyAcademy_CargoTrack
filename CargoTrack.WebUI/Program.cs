using CargoTrack.Business;
using CargoTrack.Business.Services.Abouts;
using CargoTrack.Business.Services.Branches;
using CargoTrack.Business.Services.Cities;
using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.Abouts;
using CargoTrack.DataAccess.Repositories.Branches;
using CargoTrack.DataAccess.Repositories.Cities;
using CargoTrack.Entity.Entities;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//Repositories
builder.Services.AddScoped<IAboutRepository, AboutRepository>();
builder.Services.AddScoped<IBranchRepository, BranchRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();

//Services
builder.Services.AddScoped<IAboutService, AboutService>();
builder.Services.AddScoped<IBranchService, BranchService>();
builder.Services.AddScoped<ICityService, CityService>();


// identity
builder.Services.AddIdentity<AppUser, AppRole>().AddEntityFrameworkStores<AppDbContext>();
//validations
builder.Services.AddFluentValidationAutoValidation().AddValidatorsFromAssembly(typeof(BusinessAssembly).Assembly);


builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.UseLazyLoadingProxies();
});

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
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seed Data Başlangıç
//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>(); // AppDbContext adını kendi DbContext sınıfınızla değiştirin

//    // Veritabanı yoksa oluşturur ve bekleyen migration'ları uygular (isteğe bağlı)
//    await context.Database.MigrateAsync();

//    // Eğer Cities tablosu boşsa verileri ekle
//    if (!context.Cities.Any())
//    {
//        var cities = new List<City>
//        {
//            new City { Id = Guid.NewGuid(), Name = "İstanbul" },
//            new City { Id = Guid.NewGuid(), Name = "Ankara" },
//            new City { Id = Guid.NewGuid(), Name = "İzmir" },
//            new City { Id = Guid.NewGuid(), Name = "Bursa" },
//            new City { Id = Guid.NewGuid(), Name = "Antalya" },
//            new City { Id = Guid.NewGuid(), Name = "Adana" },
//            new City { Id = Guid.NewGuid(), Name = "Konya" },
//            new City { Id = Guid.NewGuid(), Name = "Şanlıurfa" },
//            new City { Id = Guid.NewGuid(), Name = "Gaziantep" },
//            new City { Id = Guid.NewGuid(), Name = "Kocaeli" },
//            new City { Id = Guid.NewGuid(), Name = "Mersin" },
//            new City { Id = Guid.NewGuid(), Name = "Diyarbakır" },
//            new City { Id = Guid.NewGuid(), Name = "Hatay" },
//            new City { Id = Guid.NewGuid(), Name = "Manisa" },
//            new City { Id = Guid.NewGuid(), Name = "Kayseri" },
//            new City { Id = Guid.NewGuid(), Name = "Samsun" },
//            new City { Id = Guid.NewGuid(), Name = "Balıkesir" },
//            new City { Id = Guid.NewGuid(), Name = "Kahramanmaraş" },
//            new City { Id = Guid.NewGuid(), Name = "Van" },
//            new City { Id = Guid.NewGuid(), Name = "Aydın" }
//        };

//        await context.Cities.AddRangeAsync(cities);
//        await context.SaveChangesAsync();
//    }
//}
//// Seed Data Bitiş

app.Run();
