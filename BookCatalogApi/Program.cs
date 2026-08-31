using BookCatalogApi.Models;
using BookCatalogApi.Repositories;
using BookCatalogApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddSingleton<IBookService, BookService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapGet("/books", (IBookRepository repository) =>
{
    return repository.GetAll();
});

app.MapPost("/books", async (BookItem newBook, IBookRepository repository) =>
{
    var savedBook = await repository.SaveAsync(newBook);
    return savedBook;
});

app.MapGet("/books/{id:int}", (int id, IBookRepository repository) =>
{
    return repository.GetById(id);
});
app.MapPost("/books/{id:int}/borrow", (int id, IBookService service) =>
{
    var book = service.BorrowBook(id);
    return Results.Ok(book);
});
app.Run();
