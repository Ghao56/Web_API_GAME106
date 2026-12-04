using Gam106School.Dtos.TeacherStudents;

namespace Gam106School.Services;

public interface ITeacherStudentService
{
    Task<IReadOnlyList<StudentResponse>> GetStudentsAsync(
        int classId,
        string? keyword,
        CancellationToken cancellationToken);

    Task<StudentResponse> CreateStudentAsync(
        int classId,
        CreateStudentRequest request,
        CancellationToken cancellationToken);

    Task UpdateStudentAsync(
        int studentId,
        UpdateStudentRequest request,
        CancellationToken cancellationToken);

    Task ChangeClassAsync(
        int studentId,
        ChangeClassRequest request,
        CancellationToken cancellationToken);

    Task DeleteStudentAsync(int studentId, CancellationToken cancellationToken);

    Task ResetPasswordAsync(int studentId, CancellationToken cancellationToken);
}
