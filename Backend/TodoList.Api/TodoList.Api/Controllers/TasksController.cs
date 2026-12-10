using Microsoft.AspNetCore.Mvc;
using TodoList.Api.DTOs;
using TodoList.Api.Interfaces;


namespace TodoList.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        // --------------- Service injection ---------------
        private readonly ITaskService _service;

        public TasksController(ITaskService service)
        {
            _service = service;
        }
        // --------------- Get all tasks ---------------


        // [1] Get all tasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTasks(int pageNumber = 1, int pageSize = 10)
        {
            var tasks = await _service.GetTasksAsync(pageNumber, pageSize);
            return Ok(tasks);
        }

        // [2] GET By Id
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskResponseDto>> GetTaskById(int id)
        {
            // Find the task by ID
            var task = await _service.GetTaskByIdAsync(id);
            // If not found, return 404
            if (task == null) return NotFound();

            return Ok(task);
        }

        // [3] Create a new task
        [HttpPost]
        public async Task<ActionResult<TaskResponseDto>> CreateTask(CreateTaskDto dto)
        {
            var task = await _service.CreateTaskAsync(dto); // Create the task using the service

            if(!ModelState.IsValid) return BadRequest(ModelState); // If the model state is invalid, return 400

            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
        }

        // [4] Update an existing task
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTask(int id, UpdateTaskDto dto)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState); // If the model state is invalid, return 400

            // Find the task by ID
            var updateTask = await _service.UpdateAsync(id , dto);
            if (!updateTask) return NotFound(); // If not found, return 404

            return NoContent(); // Return 204 No Content
        }

        // [5] Delete a task
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTask(int id)
        {
            // Find the task by ID
            var deleteTask = await _service.DeleteTaskAsync(id);
            if (!deleteTask) return NotFound(); // If not found, return 404

            return NoContent(); // Return 204 No Content
        }

        // [6] Mark a task as completed
        [HttpPatch("{id}/complete")]
        public async Task<ActionResult> MarkTaskAsCompleted(int id)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState); // If the model state is invalid, return 400

            var markAsCompleted = await _service.MarkAsCompletedAsync(id); // Mark the task as completed
            if (!markAsCompleted) return NotFound(); // If not found, return 404

            return NoContent();
        }


    }
}
