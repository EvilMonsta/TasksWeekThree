using TaskLabThree.Models;
using TaskLabThree.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddSingleton<InMemoryStore>();
builder.Services.AddSingleton<IAuthorRepository, AuthorRepository>();
builder.Services.AddSingleton<IBookRepository, BookRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

Seed(app.Services.GetRequiredService<InMemoryStore>());

app.Run();

static void Seed(InMemoryStore store)
{
    if (store.Authors.Count > 0) return;

    var a1 = new Author { Id = store.NextAuthorId(), Name = "Hehe Boy", DateOfBirth = new DateOnly(1903, 6, 25) };
    var a2 = new Author { Id = store.NextAuthorId(), Name = "Memchik", DateOfBirth = new DateOnly(1926, 4, 28) };

    store.Authors.AddRange(new[] { a1, a2 });

    store.Books.AddRange(new[]
    {
new Book { Id = store.NextBookId(), Title = "Gagarin Potter", PublishedYear = 2000, AuthorId = a1.Id },
new Book { Id = store.NextBookId(), Title = "Wabba labba dub dub", PublishedYear = 2001, AuthorId = a1.Id },
new Book { Id = store.NextBookId(), Title = "Eminem's book", PublishedYear = 2000, AuthorId = a2.Id },
});
}