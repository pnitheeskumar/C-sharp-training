using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models.DTO;
using StudentManagementAPI.Models.Entity;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentDbContext _dbContext;

        public StudentsController(StudentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Retrieves all students.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Student>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Student>>> GetAllStudents()
        {
            var students = await _dbContext.Students.AsNoTracking().ToListAsync();
            return Ok(students);
        }

        /// <summary>
        /// Retrieves a single student by ID.
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Student>> GetStudentById(Guid id)
        {
            var student = await _dbContext.Students.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student is null)
            {
                return NotFound(new { message = $"Student with ID '{id}' was not found." });
            }

            return Ok(student);
        }

        /// <summary>
        /// Adds a new student.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Student), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Student>> AddStudent([FromBody] AddStudentDto addStudentDto)
        {
            var student = new Student
            {
                StudentId = Guid.NewGuid(),
                Name = addStudentDto.Name,
                Email = addStudentDto.Email,
                Phone = addStudentDto.Phone,
                Age = addStudentDto.Age,
                Course = addStudentDto.Course,
                Address = addStudentDto.Address
            };

            await _dbContext.Students.AddAsync(student);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudentById), new { id = student.StudentId }, student);
        }

        /// <summary>
        /// Updates an existing student by ID.
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Student>> UpdateStudent(Guid id, [FromBody] UpdateStudentDto updateStudentDto)
        {
            var student = await _dbContext.Students.FindAsync(id);
            if (student is null)
            {
                return NotFound(new { message = $"Student with ID '{id}' was not found." });
            }

            student.Name = updateStudentDto.Name;
            student.Email = updateStudentDto.Email;
            student.Phone = updateStudentDto.Phone;
            student.Age = updateStudentDto.Age;
            student.Course = updateStudentDto.Course;
            student.Address = updateStudentDto.Address;

            await _dbContext.SaveChangesAsync();

            return Ok(student);
        }

        /// <summary>
        /// Deletes a student by ID.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteStudent(Guid id)
        {
            var student = await _dbContext.Students.FindAsync(id);
            if (student is null)
            {
                return NotFound(new { message = $"Student with ID '{id}' was not found." });
            }

            _dbContext.Students.Remove(student);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}

