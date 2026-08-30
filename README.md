# Hệ thống Quản lý Cửa hàng Điện máy

Đây là dự án phần mềm quản lý cửa hàng điện máy được xây dựng theo kiến trúc phân tầng (4-tier architecture), áp dụng các nguyên lý lập trình hướng đối tượng (OOP). Hệ thống hỗ trợ tự động hóa các quy trình kinh doanh từ quản lý kho bãi, bán hàng, cho đến dịch vụ bảo hành.

## Công nghệ sử dụng
* **Ngôn ngữ:** C#
* **Kiến trúc:** Phân tầng (Presentation, Application, Infrastructure, Domain)
* **Cơ sở dữ liệu:** SQL Server, Entity Framework Core (Code-First)

## Hướng dẫn cài đặt và chạy chương trình

### Bước 1: Thiết lập dự án khởi chạy
1. Mở file Solution (`.sln`) bằng Visual Studio.
2. Ở cột Solution Explorer bên phải, nhấp chuột phải vào project **Presentation** (Tầng giao diện).
3. Chọn **Set as Startup Project**. 

### Bước 2: Khởi tạo Cơ sở dữ liệu (Database)
1. Trên thanh Menu của Visual Studio, chọn **Tools** ➔ **NuGet Package Manager** ➔ **Package Manager Console**.
2. Tại mục "Default project", xổ xuống và chọn đúng project **Infrastructure**.
3. Gõ dòng lệnh sau vào Console và nhấn Enter:
   ```bash
   Update-Database