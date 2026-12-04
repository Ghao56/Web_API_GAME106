using Gam106School.Dtos.TeacherClasses;

namespace Gam106School.Services;

public interface ITeacherClassService
{
    Task<IReadOnlyList<ClassResponse>> GetClassesAsync(CancellationToken cancellationToken);

    Task<ClassResponse> CreateClassAsync(CreateClassRequest request, CancellationToken cancellationToken);

    Task UpdateClassAsync(int classId, UpdateClassRequest request, CancellationToken cancellationToken);

    Task DeleteClassAsync(int classId, CancellationToken cancellationToken);
}
