using Gam106School.Dtos.Students;

namespace Gam106School.Services;

public interface IStudentService
{
    Task<StudentClassResponse> GetClassAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<ClassmateResponse>> GetClassmatesAsync(CancellationToken cancellationToken);
}
