using ReportingService.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy => {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
var connectionString = "Data Source=reports.db";

// Add services
builder.Services.AddControllers();

var app = builder.Build();

// --- SEEDING START ---
DbInitializer.Initialize(connectionString);
// --- SEEDING END ---

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.MapControllers();
app.Run();