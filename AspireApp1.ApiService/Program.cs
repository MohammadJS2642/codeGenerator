using AspireApp1.ApiService;
using AspireApp1.ApiService.Common;
using AspireApp1.ApiService.Generator;
using Microsoft.EntityFrameworkCore;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<ApiServiceDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

string[] summaries = ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/tables", async (ApiServiceDbContext context) =>
{
    var tables = await context.InformationSchemaTables.ToListAsync();
    var columns = await context.InformationSchemaColumns.ToListAsync();

    var result = tables
    .Select(t => new
    {
        t.TABLE_SCHEMA,
        t.TABLE_NAME,
        COLUMNS = columns
            .Where(c => c.TABLE_NAME == t.TABLE_NAME)
            .Select(cc => new
            {
                cc.COLUMN_NAME,
                cc.ORDINAL_POSITION,
                cc.IS_NULLABLE,
                cc.DATA_TYPE,
                //cc.CHARACTER_MAXIMUM_LENGTH
            })
            .ToList()
    });

    return Results.Ok(result);
}).WithName("GetTables");

app.MapGet("/generate", async (ApiServiceDbContext context) =>
{
    var tables = await context.InformationSchemaTables.ToListAsync();
    var columns = await context.InformationSchemaColumns.ToListAsync();
    var outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GeneratedApp", "Domain", "Entities");
    Directory.CreateDirectory(outputPath);

    foreach (var t in tables)
    {
        var tableColumns = columns
            .Where(c => c.TABLE_NAME == t.TABLE_NAME)
            .Select(c => new
            {
                Name = c.COLUMN_NAME,
                CSharpType = TypeMapper.MapToCSharpType(c.DATA_TYPE, true)
            }).ToList();

        CodeGenerator.GenerateEntity(outputPath, "GeneratedApp", t.TABLE_NAME, tableColumns);
    }

    return Results.Ok("Entities generated!");
});


app.MapDefaultEndpoints();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
