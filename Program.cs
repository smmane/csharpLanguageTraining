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
todoItems.MapGet("/", GetAllTodos);
todoItems.MapGet("/complete", GetCompleteTodos);
todoItems.MapGet("/{id}", GetTodo);
todoItems.MapPost("/", CreateTodo);
todoItems.MapPut("/{id}", UpdateTodo);
todoItems.MapDelete("/{id}", DeleteTodo);

//======================================================================

// todoItems.MapGet("/", async (TodoDb db) => await db.Todos.ToListAsync());
//app.UseRouting();
//app.UseAuthorization(); // Optionnel mais recommandé

// app.MapGet("/", async (TodoDb db) => await db.Todos.ToListAsync());
// todoItems.MapGet("/complete", async (TodoDb db) => await db.Todos.Where(t => t.IsComplete).ToListAsync());
// todoItems.MapGet("/{id}", async (int id, TodoDb db) =>
// await db.Todos.FindAsync(id) is Todo todo ? Results.Ok(todo) : Results.NotFound());

// todoItems.MapPost("/", async (Todo todo, TodoDb db) =>
// {
//           db.Todos.Add(todo);
//           await db.SaveChangesAsync();
//           return Results.Created($"/api/todoitems/{todo.Id}", todo);
// });

// todoItems.MapPut("/{id}", async (int id, Todo inputTodo, TodoDb db) =>
// {
//           var todo = await db.Todos.FindAsync(id);
//           if (todo is null) return Results.NotFound();
//           todo.Name = inputTodo.Name;
//           todo.IsComplete = inputTodo.IsComplete;
//           await db.SaveChangesAsync();
//           return Results.NoContent();
// });

// todoItems.MapDelete("/{id}", async (int id, TodoDb db) =>
// {
//           if (await db.Todos.FindAsync(id) is Todo todo)
//           {
//                     db.Todos.Remove(todo);
//                     await db.SaveChangesAsync();
//                     return Results.NoContent();
//           }

//           return Results.NotFound();
// });
app.Run();

//export ASPNETCORE_ENVIRONMENT=Development
//echo $ASPNETCORE_ENVIRONMENT

static async Task<IResult> GetAllTodos(TodoDb db)
{
          return TypedResults.Ok(await db.Todos.Select(x => new TodoItemDTO(x)).ToArrayAsync());
}

static async Task<IResult> GetCompleteTodos(TodoDb db)
{
          return TypedResults.Ok(await db.Todos.Where(t => t.IsComplete).Select(x => new TodoItemDTO(x)).ToListAsync());
}

static async Task<IResult> GetTodo(int id, TodoDb db)
{
          return await db.Todos.FindAsync(id)
              is Todo todo
                  ? TypedResults.Ok(new TodoItemDTO(todo))
                  : TypedResults.NotFound();
}

static async Task<IResult> CreateTodo(TodoItemDTO todoItemDTO, TodoDb db)
{
          var todoItem = new Todo
          {
                    IsComplete = todoItemDTO.IsComplete,
                    Name = todoItemDTO.Name
          };

          db.Todos.Add(todoItem);
          await db.SaveChangesAsync();

          todoItemDTO = new TodoItemDTO(todoItem);

          return TypedResults.Created($"/todoitems/{todoItem.Id}", todoItemDTO);
}

static async Task<IResult> UpdateTodo(int id, TodoItemDTO todoItemDTO, TodoDb db)
{
          var todo = await db.Todos.FindAsync(id);

          if (todo is null) return TypedResults.NotFound();

          todo.Name = todoItemDTO.Name;
          todo.IsComplete = todoItemDTO.IsComplete;

          await db.SaveChangesAsync();

          return TypedResults.NoContent();
}

static async Task<IResult> DeleteTodo(int id, TodoDb db)
{
          if (await db.Todos.FindAsync(id) is Todo todo)
          {
                    db.Todos.Remove(todo);
                    await db.SaveChangesAsync();
                    return TypedResults.NoContent();
          }

          return TypedResults.NotFound();
}

//================================================================

// static async Task<IResult> GetAllTodos(TodoDb db)
// {
//           return TypedResults.Ok(await db.Todos.ToArrayAsync());
// }

// static async Task<IResult> GetCompleteTodos(TodoDb db)
// {
//           return TypedResults.Ok(await db.Todos.Where(t => t.IsComplete).ToArrayAsync());
// }

// static async Task<IResult> GetTodo(int id, TodoDb db)
// {
//           return await db.Todos.FindAsync(id) is Todo todo ? TypedResults.Ok(todo) : TypedResults.NotFound();
// }

// static async Task<IResult> CreateTodo(Todo todo, TodoDb db)
// {
//           db.Todos.Add(todo);
//           await db.SaveChangesAsync();
//           return TypedResults.Created($"/todoitems/{todo.Id}", todo);
// }

// static async Task<IResult> UpdateTodo(int id, Todo inpoutTodo, TodoDb db)
// {
//           var todo = await db.Todos.FindAsync(id);
//           if (todo is null) return TypedResults.NotFound();
//           todo.Name = inpoutTodo.Name;
//           todo.IsComplete = inpoutTodo.IsComplete;

//           await db.SaveChangesAsync();
//           return TypedResults.NoContent();
// }


// static async Task<IResult> DeleteTodo(int id, TodoDb db)
// {
//           if (await db.Todos.FindAsync(id) is Todo todo)
//           {
//                     db.Remove(todo);
//                     await db.SaveChangesAsync();
//                     return TypedResults.NoContent();
//           }

//           return TypedResults.NotFound();
// }