using Gam106School.Auth;
using Gam106School.Common.Exceptions;
using Gam106School.Data;
using Gam106School.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gam106School.Services;

public sealed class TeacherScope(AppDbContext db, CurrentUser currentUser)
{
    public async Task<Class> GetClassAsync(int classId, CancellationToken cancellationToken)
    {
        var schoolClass = await db.Classes
            .FirstOrDefaultAsync(item => item.ClassId == classId, cancellationToken)
            ?? throw new NotFoundException("Không tìm thấy lớp học.");

        if (schoolClass.TeacherId != currentUser.Id)
        {
            throw new ForbiddenException("Bạn không phụ trách lớp học này.");
        }

        return schoolClass;
    }

    public async Task<Student> GetStudentAsync(int studentId, CancellationToken cancellationToken)
    {
        var result = await db.Students
            .Where(student => student.StudentId == studentId)
            .Select(student => new { Student = student, student.Class.TeacherId })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Không tìm thấy sinh viên.");

        if (result.TeacherId != currentUser.Id)
        {
            throw new ForbiddenException("Sinh viên không thuộc lớp bạn phụ trách.");
        }

        return result.Student;
    }
}
