using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01_02
{
    internal class Student
    {
        //1.Fields
        private string studentID;
        private string fullName;
        private float averageScore;
        private string faculty;

        //2.Properties
        public string StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }
        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public float AverageScore
        {
            get { return averageScore; }
            set { averageScore = value; }
        }

        public string Faculty
        {
            get { return faculty; }
            set { faculty = value; }
        }

        //3 constructors
        public Student()
        { 
        }
        public Student(string studentID, string fullName, float averageScore, string faculty)
        {
            this.studentID = studentID;
            this.fullName = fullName;
            this.averageScore = averageScore;
            this.faculty = faculty;
        }
        //4. methods
        public void Input()
        {
            Console.Write("Nhap MSSV: ");
            studentID = Console.ReadLine();
            Console.Write("Nhap Ho Va ten Sinh Vien: ");
            fullName = Console.ReadLine();
            Console.Write("Nhap Diem TB : ");
            averageScore = float.Parse(Console.ReadLine());
            Console.Write("Nhap Khoa: ");
            faculty = Console.ReadLine();
        }
        public void Show() 
        {
            Console.WriteLine("MSSV: {0} Ho Ten: {1} Diem TB: {2} Khoa: {3}", this.studentID, this.fullName, this.averageScore, this.faculty );  
        }

    }
}
