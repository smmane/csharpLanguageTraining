using System;

namespace TodoApiApp;

public class Todo
{
          public int Id { get; set; }
          public string? Name { get; set; }
          public bool IsComplete { get; set; }
}

/**
API	Description	Request body	Response body
GET /todoitems	Get all to-do items	None	Array of to-do items
GET /todoitems/complete	Get completed to-do items	None	Array of to-do items
GET /todoitems/{id}	Get an item by ID	None	To-do item
POST /todoitems	Add a new item	To-do item	To-do item
PUT /todoitems/{id}	Update an existing item  	To-do item	None
DELETE /todoitems/{id}    	Delete an item    	None	None
**/
