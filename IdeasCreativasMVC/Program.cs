using IdeasCreativasMVC.Services;
using IdeasCreativasMVC.Services.Analyzer;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DataService>();

// ── Analyzer Engine ──────────────────────────────────────────────
builder.Services.AddSingleton<ITextNormalizer, TextNormalizer>();
builder.Services.AddSingleton<IStopWordsProvider, FileStopWordsProvider>();
builder.Services.AddSingleton<ISimilarityAlgorithm, JaccardSimilarity>();
builder.Services.AddSingleton<ISimilarityAlgorithm, DiceSimilarity>();
builder.Services.AddSingleton<ISimilarityAlgorithm, OverlapSimilarity>();
builder.Services.AddScoped<SimilarityService>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

WebApplication app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
