using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using productManager;

var builder = WebApplication.CreateBuilder(args);

// // Ajouter DbContext avec SQLite et Lire la connection string depuis appsettings.json
builder.Services.AddDbContext<ProductContext>(
          options => options.UseSqlite(builder.Configuration.GetConnectionString("ProductDatabase")));
var app = builder.Build();

// Créer automatiquement la base au démarrage
using (var scope = app.Services.CreateScope())
{
          var db = scope.ServiceProvider.GetRequiredService<ProductContext>();
          db.Database.EnsureCreated();
}

//Retrieve All Products
app.MapGet("/products", async (ProductContext db) =>
{
          return await db.Products.ToListAsync();
}).WithName("GetAllProducts").Produces<List<Product>>(StatusCodes.Status200OK);


//Retrieve a Product by ID
app.MapGet("/products/{id}", async (int id, ProductContext db) =>
{
          return await db.Products.FindAsync(id) is Product product ? Results.Ok(product) : Results.NotFound();

}).WithName("GetProductById").Produces<Product>(StatusCodes.Status200OK).Produces(StatusCodes.Status404NotFound);

//Create a New Product
app.MapPost("/products", async (Product product, ProductContext db) =>
{
          db.Products.Add(product);
          await db.SaveChangesAsync();
          return Results.Created($"/products/{product.Id}", product);
}).WithName("CreateProduct").Produces<Product>(StatusCodes.Status201Created);

//Update an Existing Product
app.MapPut("/products/{id}", async (int id, Product UpdateProduct, ProductContext db) =>
{
          var product = await db.Products.FindAsync(id);
          if (product is null) return Results.NotFound();
          product.Name = UpdateProduct.Name;
          product.Price = UpdateProduct.Price;
          return Results.NoContent();
}).WithName("UpdateProduct").Produces(StatusCodes.Status204NoContent).Produces(StatusCodes.Status404NotFound);

//Delete a Product
app.MapDelete("/product/{id}", async (int id, ProductContext db) =>
{
          var product = await db.Products.FindAsync(id);
          if (product is null) return Results.NotFound();
          db.Products.Remove(product);
          await db.SaveChangesAsync();
          return Results.NoContent();
}).WithName("DeleteProduct").Produces(StatusCodes.Status204NoContent).Produces(StatusCodes.Status404NotFound);
app.Run();