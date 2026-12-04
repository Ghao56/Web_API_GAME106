# GAM106 School API

Web API quản lý Giảng viên – Lớp học – Sinh viên bằng .NET 9, EF Core 9 (MySQL) và JWT trong HttpOnly cookie.

## Yêu cầu

- .NET 9 SDK
- MySQL 8.4+ (đã kiểm tra với MySQL 9.7)

## Cách chạy

```powershell
cd Gam106School
dotnet restore

# Mật khẩu MySQL chỉ lưu trong user-secrets, không sửa appsettings.json
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=gam106_school;User ID=root;Password=<mat-khau>;AllowPublicKeyRetrieval=True;"

dotnet run
```

Hoặc dùng biến môi trường thay cho user-secrets:

```powershell
$env:ConnectionStrings__Default = "Server=localhost;Port=3306;Database=gam106_school;User ID=root;Password=<mat-khau>;AllowPublicKeyRetrieval=True;"
dotnet run
```

Ứng dụng tự tạo database `gam106_school`, chạy migration và seed dữ liệu ở lần khởi động đầu tiên. Swagger mở tại `http://localhost:5268/swagger`.

Nếu MySQL chạy ở cổng khác, đổi `Port` trong connection string. File `appsettings.json` chỉ chứa connection string mẫu không có mật khẩu.

## Tài khoản test

Mật khẩu của tất cả tài khoản: `Abc@123`

| Vai trò | Tài khoản | Ghi chú |
| --- | --- | --- |
| Giảng viên | GV001 | Phụ trách 2 lớp |
| Giảng viên | GV002 | Phụ trách 1 lớp |
| Sinh viên | SV001 – SV010 | Chia vào 3 lớp |

## Thử trên Swagger

1. Mở `/swagger`.
2. Gọi `POST /api/auth/login` với `{"username":"GV001","password":"Abc@123"}`.
3. Token được đặt trong cookie HttpOnly cùng origin; Swagger UI tự gửi cookie cho các request sau, không cần nút Authorize.
4. Gọi `POST /api/auth/logout` để thu hồi token.

## Danh sách endpoint

Chung:

- `POST /api/auth/login`
- `POST /api/auth/logout`
- `GET /api/me`
- `PUT /api/me/password`

Giảng viên:

- `GET /api/teacher/classes`
- `POST /api/teacher/classes`
- `PUT /api/teacher/classes/{classId}`
- `DELETE /api/teacher/classes/{classId}`
- `GET /api/teacher/classes/{classId}/students?keyword=`
- `POST /api/teacher/classes/{classId}/students`
- `PUT /api/teacher/students/{studentId}`
- `PUT /api/teacher/students/{studentId}/class`
- `DELETE /api/teacher/students/{studentId}`
- `POST /api/teacher/students/{studentId}/reset-password`

Sinh viên:

- `GET /api/student/class`
- `GET /api/student/classmates`

## Giả định đã dùng

- `GET /api/teacher/classes` trả thêm `studentCount` cho mỗi lớp.
- `PUT` và `DELETE` thành công trả `204 No Content`.
- `GET /api/student/class` trả thông tin lớp (`classCode`, `className`) và giảng viên phụ trách (`msgv`, `fullName`, `email`).
- Tên đăng nhập được tìm ở `Teacher.MSGV` trước, sau đó `Student.MSSV`; tiền tố `GV`/`SV` bảo đảm hai miền mã không trùng nhau.
- Database dùng charset `utf8mb4`, collation `utf8mb4_0900_ai_ci` (không phân biệt hoa thường).
- Ngày sinh dùng định dạng `yyyy-MM-dd`.
- Token sống 60 phút; đăng xuất đưa `jti` vào denylist trong bộ nhớ đến khi token hết hạn.

## Bảo mật

- JWT nằm trong cookie `HttpOnly`, `SameSite=Strict`, `Path=/`; production đặt `Secure`.
- `SameSite=Strict` là biện pháp chống CSRF cho cookie auth.
- Không trả token trong body hoặc header.
- Không commit mật khẩu MySQL hay khóa JWT thật. Khóa trong `appsettings.Development.json` chỉ dùng local.

## Xử lý sự cố

- MySQL 9 báo lỗi xác thực `caching_sha2_password` trên localhost không TLS: thêm `AllowPublicKeyRetrieval=True` vào connection string.
- Cổng 3306 đã bị ứng dụng khác chiếm: đổi `Port` trong connection string sang cổng MySQL đang dùng.
- Muốn tạo lại migration: cài `dotnet tool install --global dotnet-ef --version 9.*` rồi chạy `dotnet ef migrations add <Ten>` trong thư mục `Gam106School`.

## Đưa lên GitHub Public

```powershell
git init
git add .
git commit -m "Initial commit"
# Tạo repository Public trên GitHub, sau đó:
git remote add origin https://github.com/<tai-khoan>/<ten-repo>.git
git branch -M main
git push -u origin main
```
