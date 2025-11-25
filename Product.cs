using System;

namespace productManager;

public class Product
{
          public int Id { get; private set; }
          public required string Name { get; set; }
          public required decimal Price { get; set; }
          public Product() { }
          public Product(string name, decimal price) => (Name, Price) = (name, price);
          // {
          //           Name = name;
          //           Price = price;
          // }

}
