using AutoMapper;
using TodoApp.api.DTOs;
using TodoApp.api.Domain.Models;
using TodoApp.Application.DTOs;

namespace TodoApp.api.Application.Profiles
{
    public class TodoProfile : Profile
    {
        public TodoProfile()  
        {
           CreateMap<TodoItem,TodoItemDTO>().ReverseMap();
            CreateMap<CreateTodoItemDTO, TodoItem>();
            CreateMap<UpdateTodoItemDTO, TodoItemDTO>();
        }
    }
}
