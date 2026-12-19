using AMC.Services;

var builder = WebApplication.CreateBuilder(args);

// IHttpContextAccessor'ı DI container'a ekleyin
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

// Session kullanımı için gerekli hizmetleri ekleyin
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session süresi
    options.Cookie.HttpOnly = true; // Güvenlik için
    options.Cookie.IsEssential = true; // Çerezlerin gerekli olduğunu belirtir
});

// Controller ve diğer hizmetleri ekleme
builder.Services.Configure<DatabaseSettings>(builder.Configuration.GetSection("ConnectionStrings"));

builder.Services.AddScoped<LoginHelperDb>(); // LoginHelperDb'i DI container'a ekleyin
builder.Services.AddScoped<UrunHelperDb>(); // UrunHelperDb'i DI container'a ekleyin
builder.Services.AddScoped<ReceteHelperDb>(); // ReceteHelperDb'i DI container'a ekleyin
builder.Services.AddScoped<BarVeIslenmisHelper>(); // BarVeIslenmisHelper'ı DI container'a ekleyin
builder.Services.AddScoped<MutfakReceteHelper>(); // MutfakReceteHelper'ı DI container'a ekleyin
builder.Services.AddScoped<SatilanUrunHacmiHelper>(); // MutfakReceteHelper'ı DI container'a ekleyin

builder.Services.AddControllersWithViews();

var app = builder.Build();


// Session'ı kullanıma alın
app.UseSession();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();



// Route ayarları
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=login}/{id?}");

app.Run();
