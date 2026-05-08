using BookStore.Application.Interfaces;
using BookStore.Application.Services;
using BookStore.Infrastructure;
using BookStore.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Infrastructure (EF Core + UoW)
builder.Services.AddInfrastructure(builder.Configuration);

// Application services
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
