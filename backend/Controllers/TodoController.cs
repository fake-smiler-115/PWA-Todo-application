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
    private IMongoCollection<Todo> usersCollection;
    
    public TodoController()
    {
        string connectionString = "mongodb://127.0.0.1:27017";
        var client = new MongoClient(connectionString);
        var database = client.GetDatabase("TodoDb");
        usersCollection = database.GetCollection<Todo>("Todo");
    }
    
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var todos = await usersCollection
            .Find(_ => true)
            .ToListAsync();

        return Ok(todos);
    }

    [HttpPost("create")]
    public IActionResult CreateTodo(Todo todo)
    {
         usersCollection.InsertOne(todo);
         return Ok("created successfull");
    }
}