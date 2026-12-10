using AutoMapper;
using TodoList.Api.DTOs;
using TodoList.Api.Models;

namespace TodoList.Api.Mapping
{
    public class TaskProfile : Profile
    {
        public TaskProfile() {
                
            CreateMap<TodoTask, TaskResponseDto>(); // Map from TodoTask to TaskResponseDto
            CreateMap<CreateTaskDto, TodoTask>(); // Map from CreateTaskDto to TodoTask
            CreateMap<UpdateTaskDto, TodoTask>(); // Map from UpdateTaskDto to TodoTask
        }
    }
}
