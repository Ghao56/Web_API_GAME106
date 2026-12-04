using Gam106School.Auth;
using Gam106School.Common;
using Gam106School.Common.Exceptions;
using Gam106School.Data;
using Gam106School.Dtos.Account;
using Microsoft.EntityFrameworkCore;

namespace Gam106School.Services;

public sealed class AccountService(AppDbContext db, CurrentUser currentUser) : IAccountService
{
    public async Task<MeResponse> GetProfileAsync(CancellationToken cancellationToken)
    {
        if (currentUser.Role == Constants.TeacherRole)
        {
            return await db.Teachers.AsNoTracking()
                .Where(teacher => teacher.TeacherId == currentUser.Id)
                .Select(teacher => new TeacherProfileResponse(teacher.Code, teacher.FullName, teacher.Email))
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("Không tìm thấy giảng viên.");
        }

        return await db.Students.AsNoTracking()
            .Where(student => student.StudentId == currentUser.Id)
            .Select(student => new StudentProfileResponse(
                student.Code,
                student.FullName,
                student.DateOfBirth,
                student.Email,
                student.Class.ClassCode,
                student.Class.ClassName))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Không tìm thấy sinh viên.");
    }

    public async Task ChangePasswordAsync(
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        if (currentUser.Role == Constants.TeacherRole)
        {
            var teacher = await db.Teachers
                .FirstOrDefaultAsync(item => item.TeacherId == currentUser.Id, cancellationToken)
                ?? throw new NotFoundException("Không tìm thấy giảng viên.");

            teacher.PasswordHash = CreateNewPasswordHash(teacher.PasswordHash, request);
        }
        else
        {
            var student = await db.Students
                .FirstOrDefaultAsync(item => item.StudentId == currentUser.Id, cancellationToken)
                ?? throw new NotFoundException("Không tìm thấy sinh viên.");

            student.PasswordHash = CreateNewPasswordHash(student.PasswordHash, request);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static string CreateNewPasswordHash(string currentPasswordHash, ChangePasswordRequest request)
    {
        if (!PasswordHasher.Verify(request.CurrentPassword, currentPasswordHash))
        {
            throw new BadRequestException("Mật khẩu hiện tại không đúng.");
        }

        if (request.NewPassword == request.CurrentPassword)
        {
            throw new BadRequestException("Mật khẩu mới phải khác mật khẩu hiện tại.");
        }

        return PasswordHasher.Hash(request.NewPassword);
    }
}
