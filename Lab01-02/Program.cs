using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> studentList = new List<Student>();
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("=== Menu ===");
                Console.WriteLine("1. Nhap thong tin sinh vien");
                Console.WriteLine("2. Hien thi danh sach sinh vien");
                Console.WriteLine("3. Xuat ra thong tin cua cac sinh vien thuoc khoa CNTT");
                Console.WriteLine("4. Xuat ra thong tinh Sinh vien co diem TB lon hon bang 5");
                Console.WriteLine("5. Xuat ra danh sach sinh vien duoc sap xep theo diem TB tang dan");
                Console.WriteLine("6. Xuat ra danh sach sinh vien co diem TB lon hon bang 5 va thuoc khoa CNTT");
                Console.WriteLine("7. Xuat ra danh sach sinh vien co diem TB cao nhat va thuoc khoa CNTT");
                Console.WriteLine("8. So luong cua tung xep loai trong danh sach");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon mot tuy chon (0-8): ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddStudent(studentList);
                        break;
                    case "2":
                        DisplayStudentList(studentList);
                        break;
                    case "3":
                        DisplayStudentByFaculty(studentList, "CNTT");
                        break;
                    case "4":
                        DisplayStudentsWithHighAverageScore(studentList, 5);
                        break;
                    case "5":
                        SortStudentsByAverageScore(studentList);
                        break;
                    case "6":
                        DisplayStudentsByFacultyAndAverageScore(studentList, "CNTT", 5);
                        break;
                    case "7":
                        DisplayStudentsWithHighestAverageScoreByFaculty(studentList, "CNTT");
                        break;
                    case "8":
                        CountStudentRanks(studentList);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Ket thuc chuong trinh.");
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le. Vui long thu lai.");
                        break;
                }
            }
        }
        //case 1
        static void AddStudent(List<Student> studentList)
        {
            Console.WriteLine("=== Nhap thong tin Sinh Vien ===");
            Student student = new Student();
            student.Input();
            studentList.Add(student);
            Console.WriteLine("Them Sinh vien thanh cong !");
        }
        //case 2
        static void DisplayStudentList(List<Student> studentList)
        {
            Console.WriteLine("=== Danh sach chi tiet thong tin sinh vien ===");
            foreach(Student student in studentList)
            {
                student.Show();
            }    
        }
        //case 3
        static void DisplayStudentByFaculty(List<Student> studentsList,string faculty) 
        {
            Console.WriteLine("=== Danh sach sinh vien thuoc khoa {0}", faculty);
            var students = studentsList.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase));
            DisplayStudentList(studentsList);
        }
        //case 4
        static void DisplayStudentsWithHighAverageScore(List<Student> studentList, float minDTB)
        {
            Console.WriteLine("=== Danh sach sinh vien co diem TB >= {0}", minDTB);
            var students = studentList.Where(s => s.AverageScore >= minDTB);
            DisplayStudentList(studentList);
        }
        //case 5
        static void SortStudentsByAverageScore(List<Student> studentList)
        {
            Console.WriteLine("=== Danh sach sinh vien duoc sap xep theo diem trung binh tang dan ===");
            var sortedStudents = studentList.OrderBy(s => s.AverageScore).ToList();
            DisplayStudentList(sortedStudents);
        }
        //case 6
        static void DisplayStudentsByFacultyAndAverageScore(List<Student> studentList, string faculty, float minDTB)
        {
            Console.WriteLine("=== Danh sach sinh vien co diem trung binh >= {0} va thuoc khoa {1}", minDTB, faculty);
            var students = studentList.Where(s => s.AverageScore >= minDTB && s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(studentList);
        }
        //case 7
        static void DisplayStudentsWithHighestAverageScoreByFaculty(List<Student> studentList, string faculty)
        {
            
            float maxDTB = studentList.Max(s => s.AverageScore);
            Console.WriteLine("=== Danh sach sinh vien co diem trung binh cao nhat ");
            var bestStudents = studentList.Where(s => s.AverageScore == maxDTB && s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(bestStudents);

        }
        //case 8

        static void CountStudentRanks(List<Student> studentList)
        {
            int xuatSac = 0, gioi = 0, kha = 0, trungBinh = 0, yeu = 0, kem = 0;

            foreach (var s in studentList)
            {
                float score = s.AverageScore;

                if (score >= 9) xuatSac++;
                else if (score >= 8) gioi++;
                else if (score >= 7) kha++;
                else if (score >= 5) trungBinh++;
                else if (score >= 4) yeu++;
                else kem++;
            }

            Console.WriteLine("=== Thong ke xep loai sinh vien ===");
            Console.WriteLine("Xuat sac (9-10):      {0}", xuatSac);
            Console.WriteLine("Gioi (8-9):            {0}", gioi);
            Console.WriteLine("Kha (7-8):             {0}", kha);
            Console.WriteLine("Trung binh (5-7):      {0}", trungBinh);
            Console.WriteLine("Yeu (4-5):             {0}", yeu);
            Console.WriteLine("Kem (<4):              {0}", kem);
        }
    }
}
