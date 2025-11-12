using AppointmentManager.Configurations;
using AppointmentManager.Data;
using AppointmentManager.Handlers;
using AppointmentManager.Queries;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// ✅ מעקב אחרי טעינת אסמבליז (DLL)
AppDomain.CurrentDomain.AssemblyLoad += (sender, args) =>
{
    Console.WriteLine($"[Assembly Loaded] {args.LoadedAssembly.FullName}");
};

// ✅ מעקב אחרי שגיאות טעינה פנימיות
AppDomain.CurrentDomain.FirstChanceException += (sender, e) =>
{
    if (e.Exception is ReflectionTypeLoadException rtlEx)
    {
        Console.WriteLine("❌ FirstChanceException: שגיאת טעינת טיפוס");

        foreach (var loaderException in rtlEx.LoaderExceptions)
        {
            Console.WriteLine("🔍 שגיאה פנימית: " + loaderException?.Message);
        }

        foreach (var type in rtlEx.Types)
        {
            Console.WriteLine("⛔ טיפוס שלא נטען: " + type?.FullName);
        }
    }
};

// -------------------------
// 🧩 רישום תלותים ושירותים
// -------------------------

// הגדרות MongoDB
builder.Services.Configure<MongoDBSettings>(
    builder.Configuration.GetSection("MongoDBSettings"));

// הקשר למסד הנתונים
builder.Services.AddSingleton<MongoDbContext>();

// Handlers
builder.Services.AddScoped<CreateAppointmentHandler>();
builder.Services.AddScoped<DeleteAppointmentHandler>();
builder.Services.AddScoped<UpdateAppointmentHandler>();
builder.Services.AddScoped<GetAllAppointmentsHandler>();

// Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ------------------
// 📦 Build ה- App
// ------------------

WebApplication app = null!;

try
{
    app = builder.Build();
}
catch (ReflectionTypeLoadException ex)
{
    Console.WriteLine("⚠️ שגיאה בבניית היישום (builder.Build): " + ex.Message);

    foreach (var loaderException in ex.LoaderExceptions)
    {
        Console.WriteLine("🔍 שגיאה פנימית: " + loaderException?.Message);
    }

    foreach (var type in ex.Types)
    {
        Console.WriteLine("⛔ טיפוס שלא נטען: " + type?.FullName);
    }

    throw;
}

// ------------------
// 🧱 Middleware
// ------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// ------------------
// 🚀 Run the app
// ------------------

try
{
    app.Run();
}
catch (ReflectionTypeLoadException ex)
{
    Console.WriteLine("⚠️ שגיאה בהרצת היישום (app.Run): " + ex.Message);

    foreach (var loaderException in ex.LoaderExceptions)
    {
        Console.WriteLine("🔍 שגיאה פנימית: " + loaderException?.Message);
    }

    foreach (var type in ex.Types)
    {
        Console.WriteLine("⛔ טיפוס שלא נטען: " + type?.FullName);
    }

    throw;
}
