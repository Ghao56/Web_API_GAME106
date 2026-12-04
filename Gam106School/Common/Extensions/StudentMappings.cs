using Gam106School.Dtos.TeacherStudents;
using Gam106School.Entities;

namespace Gam106School.Common.Extensions;

public static class StudentMappings
{
    public static StudentResponse ToResponse(this Student student) =>
        new(student.StudentId, student.Code, student.FullName, student.DateOfBirth, student.Email);
}
