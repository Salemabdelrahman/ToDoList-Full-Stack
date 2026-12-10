using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using TodoList.Api.DTOs;
using TodoList.Api.Interfaces;
using TodoList.Api.Models;

namespace TodoList.Api.Services
{
    public class TaskService : ITaskService
    {
        // --------------- Database context ---------------
        private readonly Data.AppDbContext _context;
        private readonly IMapper _mapper;

        public TaskService(Data.AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // --------------- Actions Methods ---------------

        // [1] Get all tasks without pagination
        public async Task<IEnumerable<TaskResponseDto>> GetTasksAsync(int pageNumber, int pageSize)
        {
            return await _context.TodoTasks
                .OrderBy(t => t.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(t => _mapper.Map<TaskResponseDto>(t))
                .ToListAsync();
        }


        // [2] GET By Id
        public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
        {
            var task = await _context.TodoTasks.FindAsync(id);
            if (task == null) return null;

            return _mapper.Map<TaskResponseDto>(task);
        }

        // [3] Create a Task
        public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto)
        {
            var task = _mapper.Map<TodoTask>(dto);

            _context.TodoTasks.Add(task);
            await _context.SaveChangesAsync();

            return _mapper.Map<TaskResponseDto>(task);      

        }

        // [4] Delete a Task
        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _context.TodoTasks.FindAsync(id);
                if (task == null) return false;

            _context.TodoTasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        // [5] Update a Task
        public async Task<bool> UpdateAsync(int id, UpdateTaskDto dto)
        {
            var task = await _context.TodoTasks.FindAsync(id);
            if (task == null) return false;

            _mapper.Map(dto, task);

            await _context.SaveChangesAsync();
            return true;
        }


        // [6] Mark a Task as Completed
        public async Task<bool> MarkAsCompletedAsync(int id)
        {
            var task = await _context.TodoTasks.FindAsync(id);
            if (task == null) return false;
            task.IsCompleted = true;

            await _context.SaveChangesAsync();
            return true;
        }




        }
}
