using Gam106School.Auth;
using Gam106School.Common;
using Gam106School.Common.Exceptions;
using Gam106School.Common.Extensions;
using Gam106School.Data;
using Gam106School.Dtos.TeacherClasses;
using Gam106School.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gam106School.Services;

public sealed class TeacherClassService(
    AppDbContext db,
    TeacherScope teacherScope,
    CurrentUser currentUser) : ITeacherClassService
{
    public async Task<IReadOnlyList<ClassResponse>> GetClassesAsync(CancellationToken cancellationToken) =>
        await db.Classes.AsNoTracking()
            .Where(schoolClass => schoolClass.TeacherId == currentUser.Id)
            .OrderBy(schoolClass => schoolClass.ClassCode)
            .Select(schoolClass => new ClassResponse(
                schoolClass.ClassId,
                schoolClass.ClassCode,
                schoolClass.ClassName,
                schoolClass.Students.Count))
            .ToListAsync(cancellationToken);

    public async Task<ClassResponse> CreateClassAsync(
        CreateClassRequest request,
        CancellationToken cancellationToken)
    {
        var classCode = request.ClassCode.Trim();

        if (await db.Classes.AnyAsync(item => item.ClassCode == classCode, cancellationToken))
        {
            throw new ConflictException("Mã lớp đã tồn tại.");
        }

        var schoolClass = new Class
        {
            ClassCode = classCode,
            ClassName = request.ClassName.Trim(),
            TeacherId = currentUser.Id
        };

        db.Classes.Add(schoolClass);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.IsDuplicateKey())
        {
            throw new ConflictException("Mã lớp đã tồn tại.");
        }

        return schoolClass.ToResponse();
    }

    public async Task UpdateClassAsync(
        int classId,
        UpdateClassRequest request,
        CancellationToken cancellationToken)
    {
        var schoolClass = await teacherScope.GetClassAsync(classId, cancellationToken);
        schoolClass.ClassName = request.ClassName.Trim();
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteClassAsync(int classId, CancellationToken cancellationToken)
    {
        var schoolClass = await teacherScope.GetClassAsync(classId, cancellationToken);

        if (await db.Students.AnyAsync(student => student.ClassId == classId, cancellationToken))
        {
            throw new ConflictException("Không thể xóa lớp còn sinh viên.");
        }

        db.Classes.Remove(schoolClass);
        await db.SaveChangesAsync(cancellationToken);
    }
}
