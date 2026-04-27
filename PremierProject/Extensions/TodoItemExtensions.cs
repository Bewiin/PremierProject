using Microsoft.CodeAnalysis.CSharp.Syntax;
using PremierProject.DTO;
using PremierProject.Models;

namespace PremierProject.Extensions
{
    public static class TodoItemExtensions
    {
        public static ToDoItemDTO ToDTO(this ToDoItemDTO todoItem)
        {
            return new ToDoItemDTO             {
                Id = todoItem.Id,
                Name = todoItem.Name,
                IsComplete = todoItem.IsComplete
            };
        }
        public static TodoItem ToModel(this ToDoItemDTO dto)
        {
            return new TodoItem
            {
                Id = dto.Id,
                Name = dto.Name,
                IsComplete = dto.IsComplete
            };
        }
    }
}
