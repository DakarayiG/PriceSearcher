using PriceCompareMVC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add session services
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register HttpClient and services
builder.Services.AddHttpClient<IPriceComparisonService, PriceComparisonService>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(30);
    client.BaseAddress = new Uri("http://localhost:3000/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Add this line - IMPORTANT!

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=PriceCompare}/{action=Index}/{id?}");

app.Run();