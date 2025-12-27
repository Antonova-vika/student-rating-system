using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StudentSystem.Data;
using StudentSystem.DTOs;
using StudentSystem.Models;
using StudentSystem.Repositories;
using System.Text.Json;

namespace StudentSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GradesController : ControllerBase
{
    private readonly IBaseRepository<Grade> _repository;
    private readonly AppDbContext _context;

    public GradesController(IBaseRepository<Grade> repository, AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GradeResponseDto>>> GetAll()
    {
        var grades = await _context.grades
            .Where(g => g.DeletedAt == null)
            .Include(g => g.Student)
            .Include(g => g.Subject)
            .Include(g => g.Teacher)
            .ToListAsync();

        return Ok(grades.Select(MapToDto));
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<GradeResponseDto>> GetById(int id)
    {
        var grade = await _context.grades
            .Where(g => g.DeletedAt == null)
            .Include(g => g.Student)
            .Include(g => g.Subject)
            .Include(g => g.Teacher)
            .FirstOrDefaultAsync(g => g.ID_grade == id);

        if (grade == null) return NotFound();
        return Ok(MapToDto(grade));
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<GradeResponseDto>> Create(GradeCreateDto createDto)
    {
        try
        {
            Console.WriteLine($" Получен запрос: {JsonSerializer.Serialize(createDto)}");

            
            if (!ModelState.IsValid)
            {
                Console.WriteLine($" Невалидная модель: {ModelState}");
                return BadRequest(ModelState);
            }

            
            var student = await _context.students
                .FirstOrDefaultAsync(s => s.ID_student == createDto.ID_student);

            if (student == null)
            {
                Console.WriteLine($" Student {createDto.ID_student} не найден");
                return BadRequest($"Student with ID {createDto.ID_student} not found");
            }

            var subject = await _context.subjects
                .FirstOrDefaultAsync(s => s.ID_subject == createDto.ID_subject);

            if (subject == null)
            {
                Console.WriteLine($" Subject {createDto.ID_subject} не найден");
                return BadRequest($"Subject with ID {createDto.ID_subject} not found");
            }

            var teacher = await _context.teachers
                .FirstOrDefaultAsync(t => t.ID_teacher == createDto.ID_teacher);

            if (teacher == null)
            {
                Console.WriteLine($" Teacher {createDto.ID_teacher} не найден");
                return BadRequest($"Teacher with ID {createDto.ID_teacher} not found");
            }

            
            var grade = new Grade
            {
                ID_student = createDto.ID_student,
                ID_subject = createDto.ID_subject,
                ID_teacher = createDto.ID_teacher,
                Score = createDto.Score,
                DateAssigned = createDto.DateAssigned
            };

            Console.WriteLine($" Создаем Grade: {JsonSerializer.Serialize(grade)}");

            
            _context.grades.Add(grade);
            await _context.SaveChangesAsync();

            Console.WriteLine($" Оценка сохранена с ID: {grade.ID_grade}");

            
            var responseDto = new GradeResponseDto
            {
                ID_grade = grade.ID_grade,
                ID_student = grade.ID_student,
                ID_subject = grade.ID_subject,
                ID_teacher = grade.ID_teacher,
                StudentName = $"{student.FirstName} {student.LastName}",
                SubjectName = subject.Name,
                TeacherName = $"{teacher.FirstName} {teacher.LastName}",
                Score = grade.Score,
                DateAssigned = grade.DateAssigned
            };

            Console.WriteLine($" Возвращаем ответ: {JsonSerializer.Serialize(responseDto)}");

            return CreatedAtAction(nameof(GetById), new { id = grade.ID_grade }, responseDto);
        }
        catch (DbUpdateException dbEx)
        {
            Console.WriteLine($" DbUpdateException: {dbEx.Message}");

            if (dbEx.InnerException != null)
            {
                Console.WriteLine($" Inner: {dbEx.InnerException.Message}");

                if (dbEx.InnerException is SqlException sqlEx)
                {
                    Console.WriteLine($" SQL Error #{sqlEx.Number}: {sqlEx.Message}");

                    // Ошибка внешнего ключа
                    if (sqlEx.Number == 547)
                    {
                        return BadRequest(new
                        {
                            error = "Foreign key violation",
                            message = "Check that student, subject and teacher exist"
                        });
                    }
                }
            }

            return StatusCode(500, new { error = "Database error", message = dbEx.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Общая ошибка: {ex.Message}");
            Console.WriteLine($" StackTrace: {ex.StackTrace}");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<GradeResponseDto>> Update(int id, GradeCreateDto updateDto)
    {
        var grade = await _repository.GetByIdAsync(id);
        if (grade == null) return NotFound();

        grade.ID_student = updateDto.ID_student;
        grade.ID_subject = updateDto.ID_subject;
        grade.Score = updateDto.Score;
        grade.DateAssigned = updateDto.DateAssigned;

        var updated = await _repository.UpdateAsync(grade);
        return Ok(MapToDto(updated));
    }

    [HttpDelete("soft/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult> SoftDelete(int id)
    {
        var result = await _repository.SoftDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Grade soft deleted successfully" });
    }

    [HttpPost("restore/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult> Restore(int id)
    {
        var result = await _repository.RestoreAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Grade restored successfully" });
    }

    [HttpGet("deleted")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> GetDeleted()
    {
        var deleted = await _repository.GetDeletedAsync();
        return Ok(deleted.Select(MapToDto));
    }

    [HttpDelete("hard/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> HardDelete(int id)
    {
        var result = await _repository.HardDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Grade permanently deleted successfully" });
    }

    [HttpGet("student/{studentId}")]
    [AllowAnonymous]
    public async Task<ActionResult> GetByStudent(int studentId)
    {
        var grades = await _context.grades
            .Where(g => g.DeletedAt == null && g.ID_student == studentId)
            
            .Join(_context.subjects,
                  grade => grade.ID_subject,
                  subject => subject.ID_subject,
                  (grade, subject) => new
                  {
                      grade.ID_grade,
                      subjectId = grade.ID_subject,
                      subjectName = subject.Name, 
                      score = grade.Score,
                      dateAssigned = grade.DateAssigned,
                      createdBy = grade.CreatedBy,
                      createdAt = grade.CreatedAt,
                      studentId = grade.ID_student,
                      teacherId = grade.ID_teacher
                  })
            .ToListAsync();

        
        Console.WriteLine("=== ОТЛАДОЧНАЯ ИНФОРМАЦИЯ ===");
        Console.WriteLine($"Всего оценок: {grades.Count}");

        var groups = grades.GroupBy(g => g.subjectId);
        foreach (var group in groups)
        {
            Console.WriteLine($"SubjectId {group.Key}:");
            foreach (var name in group.Select(g => g.subjectName).Distinct())
            {
                Console.WriteLine($"  - {name}");
            }
        }

        return Ok(grades);
    }

    [HttpGet("subject/{subjectId}")]
    [AllowAnonymous]
    public async Task<ActionResult> GetBySubject(int subjectId)
    {
        var grades = await _context.grades
            .Where(g => g.DeletedAt == null && g.ID_subject == subjectId)
            .Include(g => g.Student)
            .Select(g => new
            {
                g.ID_grade,
                StudentName = $"{g.Student.LastName} {g.Student.FirstName}",
                g.Score,
                g.DateAssigned,
                g.CreatedBy,
                g.CreatedAt
            })
            .ToListAsync();

        return Ok(grades);
    }

    [HttpPost("bulk")]
    [AllowAnonymous]
    public async Task<ActionResult> CreateBulk(List<GradeCreateDto> createDtos)
    {
        var grades = createDtos.Select(dto => new Grade
        {
            ID_student = dto.ID_student,
            ID_subject = dto.ID_subject,
            Score = dto.Score,
            DateAssigned = dto.DateAssigned
        }).ToList();

        await _repository.CreateRangeAsync(grades);

        return Ok(new
        {
            Message = $"Created {grades.Count} grades successfully",
            CreatedCount = grades.Count
        });
    }

    [HttpGet("audit/{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> GetAuditInfo(int id)
    {
        var grade = await _repository.GetByIdAsync(id);
        if (grade == null) return NotFound();

        return Ok(new
        {
            grade.ID_grade,
            grade.CreatedBy,
            grade.CreatedAt,
            grade.UpdatedBy,
            grade.UpdatedAt,
            grade.DeletedAt
        });
    }

    [HttpPost("generate")]
    [AllowAnonymous]
    public async Task<ActionResult> GenerateGrades([FromBody] GradeGenerationRequestDto request)
    {
        try
        {
            var result = await GenerateGradesForStudents(request);
            return Ok(new
            {
                Message = "Генерация оценок завершена",
                GeneratedGrades = result.GeneratedGrades,
                StudentsProcessed = result.StudentsProcessed,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpPost("generate/{studentCount}")]
    [AllowAnonymous]
    public async Task<ActionResult> GenerateGrades(int studentCount)
    {
        try
        {
            var request = new GradeGenerationRequestDto
            {
                StudentCount = studentCount,
                MinGradesPerStudent = 3,
                MaxGradesPerStudent = 8,
                StartDate = new DateTime(2024, 1, 1),
                EndDate = DateTime.Now
            };

            var result = await GenerateGradesForStudents(request);
            return Ok(new
            {
                Message = $"Генерация оценок для {studentCount} студентов завершена",
                GeneratedGrades = result.GeneratedGrades,
                StudentsProcessed = result.StudentsProcessed
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
    [HttpGet("by-group/{groupId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GradeResponseDto>>> GetGradesByGroup(int groupId)
    {
        try
        {
            // Проверяем существование группы
            var groupExists = await _context.groups.AnyAsync(g => g.ID_group == groupId);
            if (!groupExists)
            {
                return NotFound(new { message = $"Группа с ID {groupId} не найдена" });
            }

            // Получаем всех студентов в группе
            var studentIds = await _context.students
                .Where(s => s.ID_group == groupId)
                .Select(s => s.ID_student)
                .ToListAsync();

            if (!studentIds.Any())
            {
                return Ok(new List<GradeResponseDto>()); // Возвращаем пустой список, если нет студентов
            }

            // Получаем все оценки для студентов этой группы
            var grades = await _context.grades
                .Include(g => g.Student) // Добавляем подключение к Student
                .Include(g => g.Subject)
                .Include(g => g.Teacher)
                .Where(g => studentIds.Contains(g.ID_student)) // Исправлена синтаксическая ошибка
                .Select(g => new GradeResponseDto
                {
                    ID_grade = g.ID_grade,
                    StudentName = g.Student.FirstName + " " + g.Student.LastName,
                    ID_student = g.ID_student,
                    SubjectName = g.Subject.Name,
                    ID_subject = g.ID_subject,
                    TeacherName = g.Teacher.FirstName + " " + g.Teacher.LastName,
                    ID_teacher = g.ID_teacher,
                   
                })
                .ToListAsync();

            return Ok(grades);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Ошибка при получении оценок", error = ex.Message });
        }
    }
    [HttpGet("generation-stats")]
    [AllowAnonymous]
    public async Task<ActionResult> GetGenerationStats()
    {
        try
        {
            var stats = await _context.students
                .Where(s => s.DeletedAt == null)
                .Select(s => new
                {
                    StudentId = s.ID_student,
                    FullName = s.FirstName,
                    Email = s.Email,
                    GroupName = s.Group,
                    GradesCount = _context.grades.Count(g => g.ID_student == s.ID_student && g.DeletedAt == null),
                    AverageGrade = _context.grades
                        .Where(g => g.ID_student == s.ID_student && g.DeletedAt == null)
                        .Average(g => (double?)g.Score) ?? 0
                })
                .OrderByDescending(s => s.AverageGrade)
                .ToListAsync();

            return Ok(stats);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = $"Ошибка при получении статистики: {ex.Message}" });
        }
    }

    [HttpDelete("clear-generated")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> ClearGeneratedGrades()
    {
        try
        {
            
            var gradesToDelete = await _context.grades.ToListAsync();
            int count = gradesToDelete.Count;

            _context.grades.RemoveRange(gradesToDelete);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Удалено {count} оценок" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet("available-data")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> GetAvailableData()
    {
        try
        {
            var studentsCount = await _context.students.CountAsync(s => s.DeletedAt == null);
            var subjectsCount = await _context.subjects.CountAsync(s => s.DeletedAt == null);
            var teachersCount = await _context.teachers.CountAsync(t => t.DeletedAt == null);
            var existingGradesCount = await _context.grades.CountAsync(g => g.DeletedAt == null);

            return Ok(new
            {
                Students = studentsCount,
                Subjects = subjectsCount,
                Teachers = teachersCount,
                ExistingGrades = existingGradesCount
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = $"Ошибка при получении данных: {ex.Message}" });
        }
    }

    // Приватный метод для генерации оценок
    private async Task<(int GeneratedGrades, int StudentsProcessed)> GenerateGradesForStudents(GradeGenerationRequestDto request)
    {
        try
        {
            Console.WriteLine("=== НАЧАЛО ГЕНЕРАЦИИ ОЦЕНОК ===");

            // Получаем студентов
            var students = await _context.students
                .Where(s => s.DeletedAt == null)
                .Take(request.StudentCount ?? 50)
                .ToListAsync();

            Console.WriteLine($"Найдено студентов: {students.Count}");

            // Получаем связи преподавателей и предметов из таблицы teachers_subjects
            var teacherSubjectRelations = await _context.teachers_subjects
                .Include(ts => ts.Teacher)
                .Include(ts => ts.Subject)
                .Where(ts => ts.DeletedAt == null &&
                             ts.Teacher.DeletedAt == null &&
                             ts.Subject.DeletedAt == null)
                .GroupBy(ts => ts.ID_subject)
                .Select(g => new
                {
                    SubjectId = g.Key,
                    Subject = g.First().Subject,
                    Teachers = g.Select(ts => ts.Teacher).ToList()
                })
                .ToListAsync();

            Console.WriteLine($"Найдено связей предмет-преподаватель: {teacherSubjectRelations.Count}");

            // Альтернативный подход если teachers_subjects нет или пуста
            if (!teacherSubjectRelations.Any())
            {
                Console.WriteLine("Таблица teachers_subjects пуста, использую альтернативный подход...");

                // Получаем отдельно предметы и преподавателей
                var subjects = await _context.subjects
                    .Where(s => s.DeletedAt == null)
                    .ToListAsync();

                var teachers = await _context.teachers
                    .Where(t => t.DeletedAt == null)
                    .ToListAsync();

                // Создаем искусственные связи (каждый преподаватель может вести любой предмет)
                teacherSubjectRelations = subjects.Select(s => new
                {
                    SubjectId = s.ID_subject,
                    Subject = s,
                    Teachers = teachers
                }).ToList();

                Console.WriteLine($"Создано искусственных связей: {teacherSubjectRelations.Count}");
            }

            if (!students.Any())
                throw new Exception("Нет доступных студентов");

            if (!teacherSubjectRelations.Any())
                throw new Exception("Нет доступных связей предметов и преподавателей");

            var random = new Random();
            var generatedGrades = 0;
            var studentsProcessed = 0;

            // Возможные оценки
            var possibleGrades = new[] { 2.0m, 3.0m, 4.0m, 5.0m };

            // Очищаем трекер изменений для повышения производительности
            _context.ChangeTracker.Clear();

            // Список для добавления оценок
            var gradesToAdd = new List<Grade>();

            foreach (var student in students)
            {
                // Определяем сколько оценок генерировать для студента
                var gradesCount = random.Next(
                    request.MinGradesPerStudent ?? 3,
                    (request.MaxGradesPerStudent ?? 8) + 1
                );

                Console.WriteLine($"Студент {student.ID_student}: генерируем {gradesCount} оценок");

                // Для отслеживания уже использованных предметов у студента
                var usedSubjectsForStudent = new HashSet<int>();

                for (int i = 0; i < gradesCount; i++)
                {
                    // Выбираем предмет со связями
                    var relation = teacherSubjectRelations[random.Next(teacherSubjectRelations.Count)];

                    // Если все предметы уже использованы, выходим из цикла
                    if (usedSubjectsForStudent.Contains(relation.SubjectId))
                    {
                        var availableRelations = teacherSubjectRelations
                            .Where(r => !usedSubjectsForStudent.Contains(r.SubjectId))
                            .ToList();

                        if (availableRelations.Any())
                        {
                            relation = availableRelations[random.Next(availableRelations.Count)];
                        }
                        else
                        {
                            // Все предметы уже использованы для этого студента
                            break;
                        }
                    }

                    usedSubjectsForStudent.Add(relation.SubjectId);

                    // Выбираем преподавателя из тех, кто ведет этот предмет
                    var teachersForSubject = relation.Teachers;
                    if (!teachersForSubject.Any())
                    {
                        Console.WriteLine($"Предмет {relation.Subject.Name} не имеет преподавателей");
                        continue;
                    }

                    var teacher = teachersForSubject[random.Next(teachersForSubject.Count)];

                    // Генерируем случайную дату в указанном диапазоне
                    var startDate = request.StartDate ?? new DateTime(2024, 1, 1);
                    var endDate = request.EndDate ?? DateTime.Now;
                    var daysRange = (endDate - startDate).Days;
                    var randomDays = daysRange > 0 ? random.Next(daysRange + 1) : 0;
                    var gradeDate = startDate.AddDays(randomDays);

                    // Создаем оценку
                    var grade = new Grade
                    {
                        ID_student = student.ID_student,
                        ID_subject = relation.SubjectId,
                        ID_teacher = teacher.ID_teacher,
                        Score = possibleGrades[random.Next(possibleGrades.Length)],
                        DateAssigned = gradeDate,
                        CreatedBy = User.Identity?.Name ?? "grade-generator",
                        CreatedAt = DateTime.Now
                    };

                    gradesToAdd.Add(grade);
                    generatedGrades++;

                    Console.WriteLine($"  Создана оценка: Предмет={relation.Subject.Name}, " +
                                    $"Преподаватель={teacher.FirstName} {teacher.LastName}, " +
                                    $"Оценка={grade.Score}");
                }

                studentsProcessed++;

                // Логируем прогресс
                Console.WriteLine($"Обработан студент {studentsProcessed}/{students.Count}");
            }

            // Сохраняем все оценки одной транзакцией
            if (gradesToAdd.Any())
            {
                Console.WriteLine($"Сохраняем {gradesToAdd.Count} оценок в базу данных...");

                try
                {
                    await _context.grades.AddRangeAsync(gradesToAdd);
                    var savedCount = await _context.SaveChangesAsync();

                    Console.WriteLine($"Успешно сохранено {savedCount} оценок");

                    // Выводим информацию о нескольких созданных оценках для проверки
                    for (int i = 0; i < Math.Min(5, gradesToAdd.Count); i++)
                    {
                        var grade = gradesToAdd[i];
                        Console.WriteLine($"Пример {i + 1}: ID={grade.ID_grade}, " +
                                        $"Студент={grade.ID_student}, " +
                                        $"Предмет={grade.ID_subject}, " +
                                        $"Преподаватель={grade.ID_teacher}");
                    }
                }
                catch (DbUpdateException dbEx)
                {
                    Console.WriteLine($"Ошибка сохранения: {dbEx.Message}");
                    if (dbEx.InnerException != null)
                    {
                        Console.WriteLine($"Внутренняя ошибка: {dbEx.InnerException.Message}");
                    }
                    throw;
                }
            }
            else
            {
                Console.WriteLine("Не было создано ни одной оценки");
            }

            Console.WriteLine("=== ЗАВЕРШЕНИЕ ГЕНЕРАЦИИ ОЦЕНОК ===");
            return (generatedGrades, studentsProcessed);
        }
        catch (Exception ex)
        {
            // Очищаем трекер в случае ошибки
            _context.ChangeTracker.Clear();
            Console.WriteLine($"ОШИБКА ГЕНЕРАЦИИ: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            throw new Exception($"Ошибка генерации оценок: {ex.Message}");
        }
    }

    private GradeResponseDto MapToDto(Grade grade)
    {
        
        _context.Entry(grade).Reference(g => g.Student).Load();
        _context.Entry(grade).Reference(g => g.Subject).Load();
        _context.Entry(grade).Reference(g => g.Teacher).Load();

        return new GradeResponseDto
        {
            ID_grade = grade.ID_grade,
            ID_student = grade.ID_student,
            ID_subject = grade.ID_subject,
            ID_teacher = grade.ID_teacher,
            StudentName = grade.Student != null ?
                $"{grade.Student.FirstName} {grade.Student.LastName}" : "Unknown",
            SubjectName = grade.Subject?.Name ?? "Unknown",
            TeacherName = grade.Teacher != null ?
                $"{grade.Teacher.FirstName} {grade.Teacher.LastName}" : "Unknown",
            Score = grade.Score,
            DateAssigned = grade.DateAssigned
        };
    }
}