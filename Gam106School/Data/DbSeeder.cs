using Gam106School.Common;
using Gam106School.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gam106School.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        var databaseHasData = await db.Teachers.AnyAsync(cancellationToken)
            || await db.Classes.AnyAsync(cancellationToken)
            || await db.Students.AnyAsync(cancellationToken);

        if (databaseHasData)
        {
            return;
        }

        var teachers = new[]
        {
            new Teacher
            {
                Code = "GV001",
                FullName = "Nguyễn Văn An",
                Email = "an.nguyen@example.com",
                PasswordHash = PasswordHasher.HashDefaultPassword()
            },
            new Teacher
            {
                Code = "GV002",
                FullName = "Trần Thị Bình",
                Email = "binh.tran@example.com",
                PasswordHash = PasswordHasher.HashDefaultPassword()
            }
        };

        db.Teachers.AddRange(teachers);
        await db.SaveChangesAsync(cancellationToken);

        var classes = new[]
        {
            new Class
            {
                ClassCode = "GAM106-01",
                ClassName = "Lập trình Web",
                TeacherId = teachers[0].TeacherId
            },
            new Class
            {
                ClassCode = "GAM106-02",
                ClassName = "Cơ sở dữ liệu",
                TeacherId = teachers[0].TeacherId
            },
            new Class
            {
                ClassCode = "GAM106-03",
                ClassName = "Phát triển ứng dụng",
                TeacherId = teachers[1].TeacherId
            }
        };

        db.Classes.AddRange(classes);
        await db.SaveChangesAsync(cancellationToken);

        var students = new[]
        {
            CreateStudent("SV001", "Nguyễn Thị Ánh", new DateOnly(2004, 1, 15), "anh.nguyen@example.com", classes[0].ClassId),
            CreateStudent("SV002", "Trần Minh Khang", new DateOnly(2003, 5, 22), "khang.tran@example.com", classes[0].ClassId),
            CreateStudent("SV003", "Lê Hoàng Phúc", new DateOnly(2004, 8, 3), "phuc.le@example.com", classes[0].ClassId),
            CreateStudent("SV004", "Phạm Thu Hà", new DateOnly(2003, 11, 9), "ha.pham@example.com", classes[0].ClassId),
            CreateStudent("SV005", "Võ Văn Hùng", new DateOnly(2002, 2, 17), "hung.vo@example.com", classes[1].ClassId),
            CreateStudent("SV006", "Đặng Thùy Linh", new DateOnly(2004, 4, 28), "linh.dang@example.com", classes[1].ClassId),
            CreateStudent("SV007", "Bùi Quốc Bảo", new DateOnly(2003, 7, 12), "bao.bui@example.com", classes[1].ClassId),
            CreateStudent("SV008", "Nguyễn Thị Mai", new DateOnly(2004, 9, 30), "mai.nguyen@example.com", classes[2].ClassId),
            CreateStudent("SV009", "Trần Anh Tuấn", new DateOnly(2002, 12, 5), "tuan.tran@example.com", classes[2].ClassId),
            CreateStudent("SV010", "Lê Thị Ngọc", new DateOnly(2003, 3, 19), "ngoc.le@example.com", classes[2].ClassId)
        };

        db.Students.AddRange(students);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static Student CreateStudent(
        string mssv,
        string fullName,
        DateOnly dateOfBirth,
        string email,
        int classId) => new()
        {
            Code = mssv,
            FullName = fullName,
            DateOfBirth = dateOfBirth,
            Email = email,
            PasswordHash = PasswordHasher.HashDefaultPassword(),
            ClassId = classId
        };
}
