using SmartDocGenAI.Infrastructure;


var builder = WebApplication.CreateBuilder(args);


var modelPath = builder.Configuration["AI:Gemma:ModelPath"];

if (string.IsNullOrWhiteSpace(modelPath))
{
    throw new InvalidOperationException(
        "Gemma model path is not configured.");
}

var absoluteModelPath = Path.IsPathRooted(modelPath)
    ? Path.GetFullPath(modelPath)
    : Path.GetFullPath(
        Path.Combine(builder.Environment.ContentRootPath, modelPath));

if (!Directory.Exists(absoluteModelPath))
{
    throw new DirectoryNotFoundException(
        $"Gemma model directory not found: {absoluteModelPath}");
}

builder.Configuration["AI:Gemma:ModelPath"] = absoluteModelPath;

// Keep your existing Gemma registration
builder.Services.AddGemmaAI(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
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
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=DocumentGeneration}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
