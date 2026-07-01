using backend.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace backend.Controllers;

[ApiController]
[Route("/api/todo")]

public class TodoController : ControllerBase
{
    private IMongoCollection<Todo> todoCollection;
    
    public TodoController()
    {
        string connectionString = "mongodb://127.0.0.1:27017";
        var client = new MongoClient(connectionString);
        var database = client.GetDatabase("TodoDb");
        todoCollection = database.GetCollection<Todo>("Todo");
    }
    
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var todos = await todoCollection
            .Find(_ => true)
            .ToListAsync();

        return Ok(todos);
    }

    [HttpPost("create")]
    public IActionResult CreateTodo(Todo todo)
    {
        todoCollection.InsertOne(todo);
         return Ok("created successfull");
    }

    [HttpPut("toggle/{todoId}")]
    public async Task<IActionResult> ToggleTodo(string todoId)
    {
        var cleanedTodoId = todoId?.Trim() ?? string.Empty;
        if (cleanedTodoId.StartsWith("todoId=", StringComparison.OrdinalIgnoreCase))
        {
            cleanedTodoId = cleanedTodoId["todoId=".Length..].Trim();
        }

        cleanedTodoId = cleanedTodoId.Trim('"');

        if (!ObjectId.TryParse(cleanedTodoId, out var objectId))
        {
            return BadRequest("Invalid todoId format.");
        }

        var filter = Builders<Todo>.Filter.Eq("_id", objectId);
        var todo = await todoCollection.Find(filter).FirstOrDefaultAsync();

        var update = Builders<Todo>.Update.Set(t => t.status, !todo.status);
        var options = new FindOneAndUpdateOptions<Todo>
        {
            ReturnDocument = ReturnDocument.After
        };

        var updatedTodo = await todoCollection.FindOneAndUpdateAsync(filter, update, options);
        return Ok(new { status = updatedTodo?.status });
    }
}

