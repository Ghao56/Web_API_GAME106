using Gam106School.Common;
using Gam106School.Common.Exceptions;
using Gam106School.Common.Extensions;
using Gam106School.Data;
using Gam106School.Dtos.TeacherStudents;
using Gam106School.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gam106School.Services;

public sealed class TeacherStudentService(
    AppDbContext db,
    TeacherScope teacherScope) : ITeacherStudentService
{
    public async Task<IReadOnlyList<StudentResponse>> GetStudentsAsync(
        int classId,
        string? keyword,
        CancellationToken cancellationToken)
    {
        await teacherScope.GetClassAsync(classId, cancellationToken);

        var query = db.Students.AsNoTracking()
            .Where(student => student.ClassId == classId);

        var searchKeyword = keyword?.Trim();
        if (!string.IsNullOrEmpty(searchKeyword))
        {
            var pattern = $"%{EscapeLikePattern(searchKeyword)}%";
            query = query.Where(student =>
                EF.Functions.Like(student.Code, pattern) ||
                EF.Functions.Like(student.FullName, pattern));
        }

        return await query
            .OrderBy(student => student.Code)
            .Select(student => new StudentResponse(
                student.StudentId,
                student.Code,
                student.FullName,
                student.DateOfBirth,
                student.Email))
            .ToListAsync(cancellationToken);
    }

    public async Task<StudentResponse> CreateStudentAsync(
        int classId,
        CreateStudentRequest request,
        CancellationToken cancellationToken)
    {
        await teacherScope.GetClassAsync(classId, cancellationToken);

        var mssv = request.Mssv.Trim();
        var codeExists = await db.Teachers.AnyAsync(teacher => teacher.Code == mssv, cancellationToken)
            || await db.Students.AnyAsync(student => student.Code == mssv, cancellationToken);

        if (codeExists)
        {
            throw new ConflictException("MSSV đã tồn tại.");
        }

        var student = new Student
        {
            Code = mssv,
            FullName = request.FullName.Trim(),
            DateOfBirth = request.DateOfBirth,
            Email = request.Email.Trim(),
            PasswordHash = PasswordHasher.HashDefaultPassword(),
            ClassId = classId
        };

        db.Students.Add(student);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.IsDuplicateKey())
        {
            throw new ConflictException("MSSV đã tồn tại.");
        }

        return student.ToResponse();
    }

    public async Task UpdateStudentAsync(
        int studentId,
        UpdateStudentRequest request,
        CancellationToken cancellationToken)
    {
        var student = await teacherScope.GetStudentAsync(studentId, cancellationToken);

        student.FullName = request.FullName.Trim();
        student.DateOfBirth = request.DateOfBirth;
        student.Email = request.Email.Trim();

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ChangeClassAsync(
        int studentId,
        ChangeClassRequest request,
        CancellationToken cancellationToken)
    {
        var student = await teacherScope.GetStudentAsync(studentId, cancellationToken);
        var targetClass = await teacherScope.GetClassAsync(request.NewClassId, cancellationToken);

        if (student.ClassId == targetClass.ClassId)
        {
            throw new BadRequestException("Sinh viên đã thuộc lớp này.");
        }

        student.ClassId = targetClass.ClassId;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteStudentAsync(int studentId, CancellationToken cancellationToken)
    {
        var student = await teacherScope.GetStudentAsync(studentId, cancellationToken);
        db.Students.Remove(student);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ResetPasswordAsync(int studentId, CancellationToken cancellationToken)
    {
        var student = await teacherScope.GetStudentAsync(studentId, cancellationToken);
        student.PasswordHash = PasswordHasher.HashDefaultPassword();
        await db.SaveChangesAsync(cancellationToken);
    }

    private static string EscapeLikePattern(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
