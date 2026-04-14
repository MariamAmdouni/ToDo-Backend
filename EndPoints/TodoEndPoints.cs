using TodoApi;
using TodoApi.Data;
using TodoApi.Dtos;
using Microsoft.EntityFrameworkCore;

namespace TodoApi.EndPoints
{
    public static class TodoEndPoints
    {   
        public static RouteGroupBuilder MapTodoEndPoints(this WebApplication app)
        {
            RouteGroupBuilder group = app.MapGroup("/todoitems");
            group.MapGet("/", GetAllTodos);
            group.MapGet("/complete", GetCompleteTodos);
            group.MapGet("/{id}", GetTodo);
            group.MapPost("/", CreateTodo);
            group.MapPut("/{id}", UpdateTodo);
            group.MapDelete("/{id}", DeleteTodo);



            static async Task<IResult> GetAllTodos(TodoDb db)
            {
                return TypedResults.Ok(await db.Todos.Select(x => new TodoItemDto(x)).ToArrayAsync());
            }

            static async Task<IResult> GetCompleteTodos(TodoDb db)
            {
                return TypedResults.Ok(await db.Todos.Where(t => t.IsComplete).Select(x => new TodoItemDto(x)).ToListAsync());
            }

            static async Task<IResult> GetTodo(int id, TodoDb db)
            {
                return await db.Todos.FindAsync(id)
                    is Todo todo
                        ? TypedResults.Ok(new TodoItemDto(todo))
                        : TypedResults.NotFound();
            }

            static async Task<IResult> CreateTodo(TodoItemDto todoItemDTO, TodoDb db)
            {
                var todoItem = new Todo
                {
                    IsComplete = todoItemDTO.IsComplete,
                    Name = todoItemDTO.Name
                };

                db.Todos.Add(todoItem);
                await db.SaveChangesAsync();

                todoItemDTO = new TodoItemDto(todoItem);

                return TypedResults.Created($"/todoitems/{todoItem.Id}", todoItemDTO);
            }

            static async Task<IResult> UpdateTodo(int id, TodoItemDto todoItemDTO, TodoDb db)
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


            return group;
        }
    }

    }