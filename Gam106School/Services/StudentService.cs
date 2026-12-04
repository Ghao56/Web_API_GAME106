using Gam106School.Auth;
using Gam106School.Common.Exceptions;
using Gam106School.Data;
using Gam106School.Dtos.Students;
using Microsoft.EntityFrameworkCore;

namespace Gam106School.Services;

public sealed class StudentService(AppDbContext db, CurrentUser currentUser) : IStudentService
{
    public async Task<StudentClassResponse> GetClassAsync(CancellationToken cancellationToken) =>
        await db.Students.AsNoTracking()
            .Where(student => student.StudentId == currentUser.Id)
            .Select(student => new StudentClassResponse(
                student.Class.ClassCode,
                student.Class.ClassName,
                student.Class.Teacher.Code,
                student.Class.Teacher.FullName,
                student.Class.Teacher.Email))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Không tìm thấy sinh viên.");

    public async Task<IReadOnlyList<ClassmateResponse>> GetClassmatesAsync(
        CancellationToken cancellationToken)
    {
        var classId = await db.Students.AsNoTracking()
            .Where(student => student.StudentId == currentUser.Id)
            .Select(student => (int?)student.ClassId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Không tìm thấy sinh viên.");

        return await db.Students.AsNoTracking()
            .Where(student => student.ClassId == classId && student.StudentId != currentUser.Id)
            .OrderBy(student => student.Code)
            .Select(student => new ClassmateResponse(student.Code, student.FullName))
            .ToListAsync(cancellationToken);
    }
}
