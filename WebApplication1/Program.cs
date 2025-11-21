using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(@"Server=LAB1502-014\SQLEXPRESS;
Database=Schoo2025lDb;Integrated Security=true; trustservercertificate=True;"));

// NECESARIO para usar controladores
builder.Services.AddControllers();

// NECESARIO para que funcione UseAuthorization()
builder.Services.AddAuthorization();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Authorization middleware
app.UseAuthorization();

// Habilitar controllers
app.MapControllers();

app.Run();
