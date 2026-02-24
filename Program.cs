using Microsoft.EntityFrameworkCore;
using TodoApi.Data;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// map controllers so the [ApiController] endpoints are reachable
app.MapControllers();

app.MapGet("/healty-check", () =>
{
    return new
    {
        status = "Healthy",
        timestamp = DateTime.UtcNow
    };
})
.WithName("GetHealthyCheck");

app.Run();

