using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public void Xuat()
    {
        Console.WriteLine($"Mã: {Id}, Tên: {Name}, Tuổi: {Age}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<Student> danhSach = new List<Student>()
        {
            new Student { Id = 1, Name = "Ân", Age = 16 },
            new Student { Id = 2, Name = "Bình Nguyễn", Age = 17 },
            new Student { Id = 3, Name = "Anh Tuấn", Age = 14 },
            new Student { Id = 4, Name = "Hà", Age = 18 },
            new Student { Id = 5, Name = "Ánh", Age = 19 }
        };

        Console.WriteLine("\n=== a.Danh sách học sinh ===");
        danhSach.ForEach(hs => hs.Xuat());

        Console.WriteLine("\n=== b.Học sinh tuổi 15 - 18 ===");
        danhSach.Where(hs => hs.Age >= 15 && hs.Age <= 18)
                .ToList().ForEach(hs => hs.Xuat());

        Console.WriteLine("\n=== c.Học sinh tên bắt đầu bằng 'A' ===");
        danhSach.Where(hs => hs.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                .ToList().ForEach(hs => hs.Xuat());

        Console.WriteLine($"\n=== d.Tổng tuổi: {danhSach.Sum(hs => hs.Age)}");

        Console.WriteLine("\n=== e.Học sinh lớn tuổi nhất ===");
        int maxAge = danhSach.Max(hs => hs.Age);
        danhSach.Where(hs => hs.Age == maxAge)
                .ToList().ForEach(hs => hs.Xuat());

        Console.WriteLine("\n=== f.Sắp xếp theo tuổi tăng dần ===");
        danhSach.OrderBy(hs => hs.Age)
                .ToList().ForEach(hs => hs.Xuat());

        Console.ReadKey();
    }
}
