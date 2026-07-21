using backend.DbContext;
using backend.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;
using Npgsql;

namespace backend.Controllers;

[ApiController]
[Route("/api/todo")]

public class TodoController : ControllerBase
{
    private TodoDbContext todoCollection;
    
    
    public TodoController(TodoDbContext context)
    {
        todoCollection = context;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var todos = await todoCollection.Todos.ToListAsync();
        return Ok(todos);
    }

    [HttpPost("create")]
    public async  Task<IActionResult> CreateTodo(Todo todo)
    {
        todoCollection.Todos.Add(todo);
        await todoCollection.SaveChangesAsync();
        return Ok("created successfull");
    }
    [HttpPatch("toggle/{id}")]
    public async Task<IActionResult> ToggleTodo(int id)
    {
        Console.WriteLine(id);
        var todo = await todoCollection.Todos.FindAsync(id);
        todo.status = !todo.status;
        await todoCollection.SaveChangesAsync();
        return Ok(todo);
    }
}