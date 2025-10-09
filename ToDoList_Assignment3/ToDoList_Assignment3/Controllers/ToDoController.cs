using Microsoft.AspNetCore.Mvc;
using ToDoList_Assignment3.Models;
using ToDoList_Assignment3.Repositories;

namespace ToDoList_Assignment3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly IToDoRepository _repository;

        public ToDoController(IToDoRepository repository)
        {
            _repository = repository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _repository.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ToDoTask task)
        {
            if (task.EndDate < task.StartDate)
                return BadRequest("End Date cannot be earlier than Start Date.");

            task.TaskId = 0;

            await _repository.AddAsync(task);
            await _repository.SaveAsync();
            return CreatedAtAction(nameof(GetById), new { id = task.TaskId }, task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ToDoTask task)
        {
            if (id != task.TaskId) return BadRequest();

            if (task.EndDate < task.StartDate)
                return BadRequest("End Date cannot be earlier than Start Date.");

            await _repository.UpdateAsync(task);
            await _repository.SaveAsync();
            return Ok(task);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync(id);
            await _repository.SaveAsync();
            return NoContent();
        }
    }
}
