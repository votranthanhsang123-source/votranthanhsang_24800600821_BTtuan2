using System;
using System.Collections.Generic;
using System.Linq;

namespace votranthanhsang_24800600821
{
    class Program
    {
        static void Print(IEnumerable<Student> list)
        {
            foreach (var s in list) Console.WriteLine(s);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Student> students = new List<Student>
            {
                new Student(1, "An", 15),
                new Student(2, "Bình", 17),
                new Student(3, "Anh", 19),
                new Student(4, "Dũng", 16),
                new Student(5, "Hà", 20),
                new Student(6, "Lan", 18)
            };

            Console.WriteLine("a. Toàn bộ danh sách:");
            Print(students);

            Console.WriteLine("\nb. Học sinh tuổi từ 15 đến 18:");
            Print(students.Where(s => s.Age >= 15 && s.Age <= 18));

            Console.WriteLine("\nc. Học sinh tên bắt đầu bằng 'A':");
            Print(students.Where(s => s.Name.StartsWith("A")));

            Console.WriteLine("\nd. Tổng tuổi: " + students.Sum(s => s.Age));

            Console.WriteLine("\ne. Học sinh tuổi lớn nhất:");
            int maxAge = students.Max(s => s.Age);
            Print(students.Where(s => s.Age == maxAge));

            Console.WriteLine("\nf. Sắp xếp theo tuổi tăng dần:");
            Print(students.OrderBy(s => s.Age));

            Console.ReadLine();
        }
    }
}