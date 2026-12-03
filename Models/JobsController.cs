using Microsoft.AspNetCore.Mvc;
using JobsApi.Models;

namespace JobsApi.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    private static readonly List<Job> Jobs = 
    [
        new Job
        {
            Id = 1, Title = "Senior React Developer", Type = "Full-Time",
            Description = "Buscamos un desarrollador front-end con experiencia en React.",
            Location = "Boston, MA", Salary = " - ",
            Company = new Company { Name = "NewTek Solutions", ContactEmail = "contact@teksolutions.com", ContactPhone = "555-555-5555" }
        },
        new Job
        {
            Id = 2, Title = "Front-End Engineer (React & Redux)", Type = "Full-Time",
            Description = "Únete a nuestro equipo en Miami, FL.",
            Location = "Miami, FL", Salary = " - ",
            Company = new Company { Name = "Veneer Solutions", ContactEmail = "contact@loremipsum.com", ContactPhone = "555-555-5555" }
        },
        new Job
        {
            Id = 3, Title = "React.js Dev", Type = "Part-Time",
            Description = "Proyectos interesantes en Brooklyn, NY.",
            Location = "Brooklyn, NY", Salary = " - ",
            Company = new Company { Name = "Dolor Cloud", ContactEmail = "contact@dolorsitamet.com", ContactPhone = "555-555-5555" }
        }
    ];

    private static int _nextId = 4;

    [HttpGet]
    public IActionResult GetAll([FromQuery] int? _page, [FromQuery] int? _per_page)
    {
        var query = Jobs.AsQueryable();
        if (_page.HasValue && _per_page.HasValue)
        {
            int skip = (_page.Value - 1) * _per_page.Value;
            query = query.Skip(skip).Take(_per_page.Value);
        }
        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var job = Jobs.FirstOrDefault(j => j.Id == id);
        if (job == null) return NotFound();
        return Ok(job);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Job job)
    {
        if (string.IsNullOrWhiteSpace(job.Title)) return BadRequest("El título es obligatorio.");
        job.Id = _nextId++;
        Jobs.Add(job);
        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Job updatedJob)
    {
        var existingJob = Jobs.FirstOrDefault(j => j.Id == id);
        if (existingJob == null) return NotFound();

        existingJob.Title = updatedJob.Title;
        existingJob.Type = updatedJob.Type;
        existingJob.Description = updatedJob.Description;
        existingJob.Location = updatedJob.Location;
        existingJob.Salary = updatedJob.Salary;
        existingJob.Company = updatedJob.Company;

        return Ok(existingJob);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var job = Jobs.FirstOrDefault(j => j.Id == id);
        if (job == null) return NotFound();
        Jobs.Remove(job);
        return NoContent();
    }
}
