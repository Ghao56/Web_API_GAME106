using Gam106School.Dtos.TeacherClasses;
using Gam106School.Entities;

namespace Gam106School.Common.Extensions;

public static class ClassMappings
{
    public static ClassResponse ToResponse(this Class schoolClass) =>
        new(schoolClass.ClassId, schoolClass.ClassCode, schoolClass.ClassName, schoolClass.Students.Count);
}
