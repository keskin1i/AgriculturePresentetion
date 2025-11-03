using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.EntityFramework;
using DataAccessLayer.Contexts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<IServiceService, ServiceMenager>();
builder.Services.AddScoped<IServiceDal, EfService>();

builder.Services.AddScoped<ITeamService, TeamMenager>();
builder.Services.AddScoped<ITeamDal, EfTeam>();

builder.Services.AddScoped<IAnnouncementService, AnnouncementMenager>();
builder.Services.AddScoped<IAnnouncementDal, EfAnnouncementDal>();

builder.Services.AddScoped<IImageService, ImageMenager>();
builder.Services.AddScoped<IImageDal, EfImageDal>();

builder.Services.AddScoped<IAddressService, AddressMenager>();
builder.Services.AddScoped<IAdressDal, EfAddressDal>();

builder.Services.AddScoped<IContactService, ContactMenager>();
builder.Services.AddScoped<IContatctDal, EfContactDal>();

builder.Services.AddScoped<ISocialMediaService, SocialMediaMenager>();
builder.Services.AddScoped<ISocialMediaDal, EfSocialMediaDal>();

builder.Services.AddScoped<IAboutService, AboutMenager>();
builder.Services.AddScoped<IAboutDal, EfAboutDal>();

builder.Services.AddScoped<IAdminService, AdminMenegar>();
builder.Services.AddScoped<IAdminDal, EfAdminDal>();

builder.Services.AddDbContext<AgricultureContext>();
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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
