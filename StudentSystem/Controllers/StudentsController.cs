using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentSystem.Data;
using StudentSystem.DTOs;
using StudentSystem.Models;
using StudentSystem.Repositories;
using StudentSystem.Services;

namespace StudentSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _studentRepository;
    private readonly INameGeneratorService _nameGenerator;
    private readonly AppDbContext _context;

    public StudentsController(IStudentRepository studentRepository, INameGeneratorService nameGenerator, AppDbContext context)
    {
        _studentRepository = studentRepository;
        _nameGenerator = nameGenerator;
        _context = context;
    }

    [HttpGet]
    
    public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetAll()
    {
        var students = await _studentRepository.GetAllAsync();
        return Ok(students.Select(MapToDto));
    }

    

    [HttpPut("{id}")]
    
    public async Task<ActionResult<StudentResponseDto>> Update(int id, StudentUpdateDto updateDto)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student == null) return NotFound();

        student.ID_group = updateDto.ID_group;
        student.LastName = updateDto.LastName;
        student.FirstName = updateDto.FirstName;
        student.MiddleName = updateDto.MiddleName;
        student.Email = updateDto.Email;

        var updated = await _studentRepository.UpdateAsync(student);
        return Ok(MapToDto(updated));
    }

    [HttpDelete("soft/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult> SoftDelete(int id)
    {
        var result = await _studentRepository.SoftDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Student soft deleted successfully" });
    }

    [HttpPost("restore/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Restore(int id)
    {
        var result = await _studentRepository.RestoreAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Student restored successfully" });
    }

    [HttpGet("deleted")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetDeleted()
    {
        var deleted = await _studentRepository.GetDeletedAsync();
        return Ok(deleted.Select(MapToDto));
    }

    [HttpDelete("hard/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> HardDelete(int id)
    {
        var result = await _studentRepository.HardDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Student permanently deleted successfully" });
    }

    [HttpPost("generate/{count}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GenerateStudents(int count,
        [FromQuery] int minGroupId = 1,
        [FromQuery] int maxGroupId = 5)
    {
        try
        {
            if (minGroupId > maxGroupId)
                return BadRequest("minGroupId cannot be greater than maxGroupId");

            var existingGroups = await _context.groups
                .Where(g => g.ID_group >= minGroupId && g.ID_group <= maxGroupId)
                .ToListAsync();

            if (!existingGroups.Any())
                return BadRequest($"No groups found with IDs between {minGroupId} and {maxGroupId}");

            var students = new List<Student>();
            var usedEmails = new HashSet<string>();
            var random = new Random();

            for (int i = 0; i < count; i++)
            {
                var (firstName, lastName, middleName) = _nameGenerator.GenerateSlavicName();
                var email = _nameGenerator.GenerateEmail(firstName, lastName);

                while (usedEmails.Contains(email))
                {
                    email = _nameGenerator.GenerateEmail(firstName, lastName);
                }
                usedEmails.Add(email);

                var randomGroup = existingGroups[random.Next(existingGroups.Count)];

                students.Add(new Student
                {
                    ID_group = randomGroup.ID_group,
                    FirstName = firstName,
                    LastName = lastName,
                    MiddleName = middleName,
                    Email = email
                });
            }

            await _studentRepository.CreateRangeAsync(students);

            var distribution = students
                .GroupBy(s => s.ID_group)
                .Select(g => new
                {
                    GroupId = g.Key,
                    Count = g.Count(),
                    GroupName = existingGroups.First(gr => gr.ID_group == g.Key).Name
                })
                .OrderBy(d => d.GroupId)
                .ToList();

            return Ok(new
            {
                Message = $"Generated {count} students randomly distributed across groups {minGroupId}-{maxGroupId}",
                TotalGroups = existingGroups.Count,
                GroupRange = $"{minGroupId}-{maxGroupId}",
                Distribution = distribution
            });
        }
        catch (Exception ex)
        {
            return BadRequest($"Error generating students: {ex.Message}");
        }
    }

    [HttpGet("by-group/{groupId}")]
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<ActionResult> GetByGroup(int groupId)
    {
        var students = await _studentRepository.GetByGroupAsync(groupId);
        return Ok(students.Select(s => new
        {
            s.ID_student,
            s.LastName,
            s.FirstName,
            s.MiddleName,
            s.Email,
            s.CreatedBy,
            s.CreatedAt,
            s.UpdatedBy,
            s.UpdatedAt
        }));
    }

    [HttpGet("audit/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetAuditInfo(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student == null) return NotFound();

        return Ok(new
        {
            student.ID_student,
            student.CreatedBy,
            student.CreatedAt,
            student.UpdatedBy,
            student.UpdatedAt,
            student.DeletedAt
        });
    }

    [HttpGet("{id}/dashboard")]
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<ActionResult<StudentDashboardDto>> GetStudentDashboard(int id)
    {
        try
        {
            Console.WriteLine($" Запрос дашборда для студента ID: {id}");

            
            var student = await _studentRepository.GetWithDetailsAsync(id);
            if (student == null)
            {
                Console.WriteLine($" Студент не найден через репозиторий");
                return NotFound();
            }
            Console.WriteLine($" Студент найден: {student.LastName} {student.FirstName}");

            
            Console.WriteLine($" Загрузка оценок без Include...");
            var grades = await _context.grades
                .Where(g => g.ID_student == id && g.DeletedAt == null)
                .ToListAsync();
            Console.WriteLine($" Найдено оценок: {grades.Count}");

            
            if (grades.Any())
            {
                Console.WriteLine($" Загрузка предметов...");
                var subjectIds = grades.Select(g => g.ID_subject).Distinct().ToList();
                var subjects = await _context.subjects
                    .Where(s => subjectIds.Contains(s.ID_subject) && s.DeletedAt == null)
                    .Include(s => s.TeacherSubjects)
                    .ThenInclude(ts => ts.Teacher)
                    .ToListAsync();
                Console.WriteLine($" Загружено предметов: {subjects.Count}");

                
                foreach (var grade in grades)
                {
                    grade.Subject = subjects.FirstOrDefault(s => s.ID_subject == grade.ID_subject);
                }
            }

            
            var averageGrade = grades.Any() ? grades.Average(g => g.Score) : 0;
            var subjectsCount = grades.Select(g => g.ID_subject).Distinct().Count();

            
            var groupStudents = await _context.students
                .Where(s => s.ID_group == student.ID_group && s.DeletedAt == null)
                .ToListAsync();

            var rank = 1; 

            
            var dashboard = new StudentDashboardDto
            {
                Profile = MapToDto(student),
                AverageGrade = Math.Round(averageGrade, 2),
                Rank = rank,
                TotalInGroup = groupStudents.Count,
                SubjectsCount = subjectsCount,
                Performance = Math.Round(averageGrade / 5 * 100, 1),
                Grades = grades.Select(g => new StudentGradeDto
                {
                    ID_grade = g.ID_grade,
                    SubjectName = g.Subject?.Name ?? "Неизвестно",
                    TeacherName = GetTeacherName(g.Subject),
                    Score = g.Score,
                    DateAssigned = g.DateAssigned
                }).ToList(),
                SubjectsProgress = CalculateSubjectsProgress(grades)
            };

            Console.WriteLine($" Дашборд успешно создан");
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка: {ex.Message}");
            Console.WriteLine($" StackTrace: {ex.StackTrace}");

            
            var student = await _studentRepository.GetWithDetailsAsync(id);
            if (student == null) return NotFound();

            var simpleDashboard = new StudentDashboardDto
            {
                Profile = MapToDto(student),
                AverageGrade = 0,
                Rank = 1,
                TotalInGroup = 1,
                SubjectsCount = 0,
                Performance = 0,
                Grades = new List<StudentGradeDto>(),
                SubjectsProgress = new List<SubjectProgressDto>()
            };

            return Ok(simpleDashboard);
        }
    }

    [HttpGet("{id}/grades")]
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<ActionResult> GetStudentGrades(int id)
    {
        
        var currentUsername = User.Identity?.Name;
        var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == currentUsername);

        if (currentUser?.Role == "Student" && currentUser.Username != id.ToString())
            return Forbid();

  
        var uniqueGrades = await _context.grades
            .Where(g => g.ID_student == id && g.DeletedAt == null)
            .Select(g => new
            {
                g.ID_grade,
                g.ID_subject,
                g.Score,
                g.DateAssigned
            })
            .Distinct() 
            .ToListAsync();

       
        var result = new List<StudentGradeDto>();

        foreach (var grade in uniqueGrades)
        {
            var subject = await _context.subjects
                .FirstOrDefaultAsync(s => s.ID_subject == grade.ID_subject);

            var teacher = await _context.grades
                .Where(g => g.ID_grade == grade.ID_grade)
                .Select(g => g.Teacher)
                .FirstOrDefaultAsync();

            result.Add(new StudentGradeDto
            {
                ID_grade = grade.ID_grade,
                SubjectName = subject?.Name ?? "Неизвестный предмет",
                TeacherName = teacher != null ?
                    $"{teacher.LastName} {teacher.FirstName} {teacher.MiddleName}"
                    : "Преподаватель не указан",
                Score = grade.Score,
                DateAssigned = grade.DateAssigned
            });
        }

        return Ok(result.OrderByDescending(g => g.DateAssigned));
    }

    [HttpGet("{id}/progress-chart")]
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<ActionResult<ChartDataDto>> GetProgressChart(int id)
    {
        // Проверка доступа
        var currentUsername = User.Identity?.Name;
        var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == currentUsername);

        if (currentUser?.Role == "Student" && currentUser.Username != id.ToString())
            return Forbid();

        var grades = await _context.grades
            .Where(g => g.ID_student == id && g.DeletedAt == null)
            .OrderBy(g => g.DateAssigned)
            .ToListAsync();

        
        var monthlyAverages = grades
            .GroupBy(g => new { g.DateAssigned.Year, g.DateAssigned.Month })
            .Select(g => new
            {
                Period = $"{g.Key.Year}-{g.Key.Month:00}",
                Average = g.Average(x => x.Score)
            })
            .OrderBy(x => x.Period)
            .ToList();

        var chartData = new ChartDataDto
        {
            Labels = monthlyAverages.Select(x => x.Period).ToList(),
            Data = monthlyAverages.Select(x => Math.Round(x.Average, 2)).ToList()
        };

        return Ok(chartData);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id)
    {
        try
        {
            Console.WriteLine($" GetById called with id: {id}");
            Console.WriteLine($"User: {User.Identity?.Name}, Authenticated: {User.Identity?.IsAuthenticated}");

            
            var studentDirect = await _context.students
                .FirstOrDefaultAsync(s => s.ID_student == id);
            Console.WriteLine($" Direct query result: {studentDirect != null}");

           
            var student = await _studentRepository.GetWithDetailsAsync(id);
            Console.WriteLine($"Repository result: {student != null}");

            if (student == null)
            {
                Console.WriteLine($"Student with ID {id} not found in repository");

                
                var allIds = await _context.students.Select(s => s.ID_student).ToListAsync();
                Console.WriteLine($" Available student IDs: {string.Join(", ", allIds)}");

                return NotFound();
            }

            Console.WriteLine($"Student found: {student.LastName} {student.FirstName}");
            return Ok(MapToDto(student));
        }
        catch (Exception ex)
        {
            Console.WriteLine($" ERROR: {ex.Message}");
            
            return StatusCode(500, $"Internal error: {ex.Message}");
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<StudentResponseDto>> Create(StudentCreateDto createDto)
    {
        var student = new Student
        {
            ID_group = createDto.ID_group,
            LastName = createDto.LastName,
            FirstName = createDto.FirstName,
            MiddleName = createDto.MiddleName,
            Email = createDto.Email
        };

        var created = await _studentRepository.CreateAsync(student);
        return CreatedAtAction(nameof(GetById), new { id = created.ID_student }, MapToDto(created));
    }
    
    private string GetTeacherName(Subject? subject)
    {
        if (subject?.TeacherSubjects == null) return "Не назначен";

        var teacher = subject.TeacherSubjects
            .FirstOrDefault(ts => ts.DeletedAt == null)?.Teacher;

        return teacher != null
            ? $"{teacher.LastName} {teacher.FirstName[0]}.{teacher.MiddleName[0]}."
            : "Не назначен";
    }

    private List<SubjectProgressDto> CalculateSubjectsProgress(List<Grade> grades)
    {
        return grades
            .GroupBy(g => new { g.ID_subject, SubjectName = g.Subject?.Name ?? "Неизвестно" })
            .Select(g => new SubjectProgressDto
            {
                SubjectName = g.Key.SubjectName,
                AverageGrade = Math.Round(g.Average(x => x.Score), 2),
                GradesCount = g.Count(),
                Progress = Math.Round(g.Average(x => x.Score) / 5 * 100, 1)
            })
            .ToList();
    }

    private StudentResponseDto MapToDto(Student student)
    {
        return new StudentResponseDto
        {
            ID_student = student.ID_student,
            FullName = $"{student.LastName} {student.FirstName} {student.MiddleName}",
            Email = student.Email,
            GroupName = student.Group?.Name ?? "Unknown",
            FacultyName = student.Group?.Faculty?.Name ?? "Unknown"
        };
    }
}