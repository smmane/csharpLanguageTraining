using Microsoft.EntityFrameworkCore;
using TodoApiApp;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<TodoDb>(opt => opt.UseInMemoryDatabase("TodoList"));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ⚠️ AJOUTER le service d'autorisation
//builder.Services.AddAuthorization();

// ENREGISTREMENT DES SERVICES
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
          config.DocumentName = "TodoApiApp";
          config.Title = "TodoApiApp v1";
          config.Version = "v1";
});
var app = builder.Build();


// ACTIVATION DU MIDDLEWARE DANS LE PIPELINE
if (app.Environment.IsDevelopment())
{
          app.UseOpenApi(); // Generate /swagger/{documentName}.json
          app.UseSwaggerUi(config =>
          {
                    config.DocumentTitle = "TodoApiApp";
                    config.Path = "/swagger";
                    config.DocumentPath = "/swagger/{documentName}/swagger.json";
                    // config.DocExpansion = "list";
          });
}

var todoItems = app.MapGroup("/api/todoitems");
todoItems.MapGet("/", async (TodoDb db) => await db.Todos.ToListAsync());

//
//app.UseRouting();
//app.UseAuthorization(); // Optionnel mais recommandé

// app.MapGet("/api/todoitems", async (TodoDb db) => await db.Todos.ToListAsync());
app.MapGet("/complete", async (TodoDb db) => await db.Todos.Where(t => t.IsComplete).ToListAsync());
app.MapGet("/{id}", async (int id, TodoDb db) =>
await db.Todos.FindAsync(id) is Todo todo ? Results.Ok(todo) : Results.NotFound());

app.MapPost("/", async (Todo todo, TodoDb db) =>
{
          db.Todos.Add(todo);
          await db.SaveChangesAsync();
          return Results.Created($"/api/todoitems/{todo.Id}", todo);
});

app.MapPut("/{id}", async (int id, Todo inputTodo, TodoDb db) =>
{
          var todo = await db.Todos.FindAsync(id);
          if (todo is null) return Results.NotFound();
          todo.Name = inputTodo.Name;
          todo.IsComplete = inputTodo.IsComplete;
          await db.SaveChangesAsync();
          return Results.NoContent();
});

app.MapDelete("/{id}", async (int id, TodoDb db) =>
{
          if (await db.Todos.FindAsync(id) is Todo todo)
          {
                    db.Todos.Remove(todo);
                    await db.SaveChangesAsync();
                    return Results.NoContent();
          }

          return Results.NotFound();
});
app.Run();