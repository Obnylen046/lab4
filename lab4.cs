using System;
using System.Collections.Generic;
using System.Linq;

namespace project
{
    // Интерфейсы по заданию
    public interface IStudentPerformance
    {
        bool IsExcellent();
        bool HasThreeTwos();
        double GetAverageGrade();
    }

    public interface IPrintable
    {
        string ToDisplayString();
    }

    // Многоадресный делегат для проверки методов класса Student
    public delegate void StudentTestDelegate(Student student);

    public class Student : IStudentPerformance, IPrintable
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public int Course { get; set; }
        public Dictionary<string, int> Grades { get; set; }

        public Student(string id, string fullName, int course)
        {
            Id = id;
            FullName = fullName;
            Course = course;
            Grades = new Dictionary<string, int>();
        }

        public void AddGrade(string subject, int grade)
        {
            Grades[subject] = grade;
        }

        // Проверяет является ли студент отличником
        public bool IsExcellent()
        {
            if (Grades.Count == 0) return false;
            return Grades.Values.All(grade => grade == 5);
        }

        // Проверяет есть ли у студента три двойки
        public bool HasThreeTwos()
        {
            return Grades.Values.Count(grade => grade == 2) >= 3;
        }

        // Вычисляет средний балл студента
        public double GetAverageGrade()
        {
            if (Grades.Count == 0) return 0;
            return Grades.Values.Average();
        }

        // Форматирует строку для отображения информации о студенте
        public string ToDisplayString()
        {
            return $"{FullName} (ID: {Id}, Курс: {Course}, Средний балл: {GetAverageGrade():F2})";
        }

        public override string ToString()
        {
            return ToDisplayString();
        }
    }

    public class Group
    {
        public string Name { get; set; }
        public int Course { get; set; }
        public List<Student> Students { get; set; }

        public Group(string name, int course)
        {
            Name = name;
            Course = course;
            Students = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        public void RemoveStudent(Student student)
        {
            Students.Remove(student);
        }

        public override string ToString()
        {
            return $"Группа: {Name} (Курс: {Course}, Студентов: {Students.Count})";
        }
    }

    public class Institute
    {
        public string Name { get; set; }
        public List<string> Subjects { get; set; }
        public List<Group> Groups { get; set; }

        public Institute(string name)
        {
            Name = name;
            Subjects = new List<string>();
            Groups = new List<Group>();
        }

        public void AddSubject(string subject)
        {
            if (!Subjects.Contains(subject))
                Subjects.Add(subject);
        }

        public void AddGroup(Group group)
        {
            Groups.Add(group);
        }

        public override string ToString()
        {
            return $"Институт: {Name} (Групп: {Groups.Count}, Предметов: {Subjects.Count})";
        }
    }

    public class DataManager
    {
        public List<Institute> Institutes { get; set; }
        private int studentAutoId = 1;

        // Делегат агрегирует тесты Student
        public StudentTestDelegate StudentTester { get; private set; }

        public DataManager()
        {
            Institutes = new List<Institute>();
            InitializeTestData();
            InitializeStudentTester();
        }

        // Инициализация тестовых данных
        private void InitializeTestData()
        {
            var itInstitute = new Institute("Институт информационных технологий");
            itInstitute.AddSubject("Программирование");
            itInstitute.AddSubject("Базы данных");
            itInstitute.AddSubject("Алгоритмы");

            var mathInstitute = new Institute("Институт математики");
            mathInstitute.AddSubject("Математический анализ");
            mathInstitute.AddSubject("Дискретная математика");

            var group1 = new Group("ИТ-21-1", 1);
            var group2 = new Group("ИТ-21-2", 1);
            var group3 = new Group("МАТ-21-1", 1);

            var students = new List<Student>
{
new Student("S001", "Иван Иванов", 1),
new Student("S002", "Петр Петров", 1),
new Student("S003", "Анна Сидорова", 1),
new Student("S004", "Мария Козлова", 1),
new Student("S005", "Алексей Смирнов", 1),
new Student("S006", "Елена Васильева", 1)
};

            students[0].AddGrade("Программирование", 2);
            students[0].AddGrade("Базы данных", 2);
            students[0].AddGrade("Алгоритмы", 2);

            students[1].AddGrade("Программирование", 4);
            students[1].AddGrade("Базы данных", 5);
            students[1].AddGrade("Алгоритмы", 3);

            students[2].AddGrade("Программирование", 2);
            students[2].AddGrade("Базы данных", 2);
            students[2].AddGrade("Алгоритмы", 2);

            students[3].AddGrade("Программирование", 5);
            students[3].AddGrade("Базы данных", 4);
            students[3].AddGrade("Алгоритмы", 5);

            students[4].AddGrade("Программирование", 2);
            students[4].AddGrade("Базы данных", 2);
            students[4].AddGrade("Алгоритмы", 2);

            students[5].AddGrade("Математический анализ", 4);
            students[5].AddGrade("Дискретная математика", 3);

            foreach (var student in students.Take(3))
                group1.AddStudent(student);
            foreach (var student in students.Skip(3).Take(2))
                group2.AddStudent(student);
            group3.AddStudent(students[5]);

            itInstitute.AddGroup(group1);
            itInstitute.AddGroup(group2);
            mathInstitute.AddGroup(group3);

            Institutes.Add(itInstitute);
            Institutes.Add(mathInstitute);
            studentAutoId = 7;
        }

        // Инициализация делегата для тестирования студентов
        private void InitializeStudentTester()
        {
            StudentTester = TestIsExcellent;
            StudentTester += TestHasThreeTwos;
            StudentTester += TestAverage;
        }

        // Тест на отличника
        private void TestIsExcellent(Student s)
        {
            Console.WriteLine($"Отличник: {s.FullName} => {s.IsExcellent()}");
        }

        // Тест на наличие трех двоек
        private void TestHasThreeTwos(Student s)
        {
            Console.WriteLine($"Имеет три двойки: {s.FullName} => {s.HasThreeTwos()}");
        }

        // Тест среднего балла
        private void TestAverage(Student s)
        {
            Console.WriteLine($"Средний балл: {s.FullName} => {s.GetAverageGrade():F2}");
        }

        // Поиск группы студента
        public string FindGroupName(Student student)
        {
            foreach (var institute in Institutes)
            {
                foreach (var group in institute.Groups)
                {
                    if (group.Students.Contains(student))
                        return $"{institute.Name} - {group.Name}";
                }
            }
            return "Неизвестная группа";
        }

        // Выбор института из списка
        public Institute PickInstitute()
        {
            if (Institutes.Count == 0)
            {
                Console.WriteLine("Институтов нет.");
                return null;
            }

            Console.WriteLine("\n=== ВЫБОР ИНСТИТУТА ===");
            for (int i = 0; i < Institutes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Institutes[i]}");
            }

            Console.Write("Номер института: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= Institutes.Count)
                return Institutes[index - 1];

            Console.WriteLine("Неверный выбор.");
            return null;
        }

        // Выбор группы в институте
        public Group PickGroup(Institute institute)
        {
            if (institute.Groups.Count == 0)
            {
                Console.WriteLine("Групп нет.");
                return null;
            }

            Console.WriteLine("\n=== ВЫБОР ГРУППЫ ===");
            for (int i = 0; i < institute.Groups.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institute.Groups[i]}");
            }

            Console.Write("Номер группы: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= institute.Groups.Count)
                return institute.Groups[index - 1];

            Console.WriteLine("Неверный выбор.");
            return null;
        }

        // Выбор студента в группе
        public Student PickStudent(Group group)
        {
            if (group.Students.Count == 0)
            {
                Console.WriteLine("Студентов нет.");
                return null;
            }

            Console.WriteLine("\n=== ВЫБОР СТУДЕНТА ===");
            for (int i = 0; i < group.Students.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {group.Students[i]}");
            }

            Console.Write("Номер студента: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= group.Students.Count)
                return group.Students[index - 1];

            Console.WriteLine("Неверный выбор.");
            return null;
        }

        // Получение студентов первого курса с тремя двойками
        public List<Student> GetFirstYearStudentsWithThreeTwos()
        {
            var result = new List<Student>();
            foreach (var institute in Institutes)
            {
                foreach (var group in institute.Groups.Where(g => g.Course == 1))
                {
                    result.AddRange(group.Students.Where(s => s.HasThreeTwos()));
                }
            }
            return result;
        }

        // Удаление студентов первого курса с тремя двойками
        public int RemoveFirstYearStudentsWithThreeTwos()
        {
            var studentsToRemove = GetFirstYearStudentsWithThreeTwos();
            int removedCount = studentsToRemove.Count;

            foreach (var student in studentsToRemove)
            {
                foreach (var institute in Institutes)
                {
                    foreach (var group in institute.Groups)
                    {
                        if (group.Students.Contains(student))
                        {
                            group.RemoveStudent(student);
                            break;
                        }
                    }
                }
            }

            return removedCount;
        }

        // Получение всех отличников
        public List<Student> GetExcellentStudents()
        {
            var result = new List<Student>();
            foreach (var institute in Institutes)
            {
                foreach (var group in institute.Groups)
                {
                    result.AddRange(group.Students.Where(s => s.IsExcellent()));
                }
            }
            return result;
        }

        // Получение среднего балла по группам
        public Dictionary<string, double> GetAverageGradeByGroups()
        {
            var result = new Dictionary<string, double>();
            foreach (var institute in Institutes)
            {
                foreach (var group in institute.Groups)
                {
                    if (group.Students.Count > 0)
                    {
                        double avg = group.Students.Average(s => s.GetAverageGrade());
                        result.Add($"{institute.Name} - {group.Name}", avg);
                    }
                }
            }
            return result;
        }

        // Получение количества студентов по курсам
        public Dictionary<int, int> GetStudentsCountByCourse()
        {
            var result = new Dictionary<int, int>();
            foreach (var institute in Institutes)
            {
                foreach (var group in institute.Groups)
                {
                    if (!result.ContainsKey(group.Course))
                        result[group.Course] = 0;
                    result[group.Course] += group.Students.Count;
                }
            }
            return result;
        }

        // Добавление студента в группу
        public void AddStudentToGroup()
        {
            var institute = PickInstitute();
            if (institute == null) return;

            var group = PickGroup(institute);
            if (group == null) return;

            Console.Write("ФИО студента: ");
            var fullName = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(fullName))
            {
                Console.WriteLine("Имя не может быть пустым.");
                return;
            }

            var studentId = $"S{studentAutoId++:000}";
            var student = new Student(studentId, fullName, group.Course);
            group.AddStudent(student);

            Console.WriteLine($"Студент {fullName} добавлен в группу {group.Name} с ID {studentId}");
        }

        // Добавление оценки студенту
        public void AddGradeToStudent()
        {
            var institute = PickInstitute();
            if (institute == null) return;

            var group = PickGroup(institute);
            if (group == null) return;

            var student = PickStudent(group);
            if (student == null) return;

            if (institute.Subjects.Count == 0)
            {
                Console.WriteLine("В институте нет предметов.");
                return;
            }

            Console.WriteLine("\nДоступные предметы:");
            for (int i = 0; i < institute.Subjects.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institute.Subjects[i]}");
            }

            Console.Write("Выберите предмет: ");
            if (int.TryParse(Console.ReadLine(), out int subjectIndex) && subjectIndex >= 1 && subjectIndex <= institute.Subjects.Count)
            {
                var subject = institute.Subjects[subjectIndex - 1];

                Console.Write("Введите оценку (2-5): ");
                if (int.TryParse(Console.ReadLine(), out int grade) && grade >= 2 && grade <= 5)
                {
                    student.AddGrade(subject, grade);
                    Console.WriteLine($"Оценка {grade} по предмету '{subject}' добавлена студенту {student.FullName}");
                }
                else
                {
                    Console.WriteLine("Неверная оценка. Допустимые значения: 2-5.");
                }
            }
            else
            {
                Console.WriteLine("Неверный выбор предмета.");
            }
        }

        // Запуск интерактивного меню
        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n=== УПРАВЛЕНИЕ УНИВЕРСИТЕТОМ ===");
                Console.WriteLine("1. Добавить студента в группу");
                Console.WriteLine("2. Добавить оценку студенту");
                Console.WriteLine("3. Показать студентов с тремя двойками");
                Console.WriteLine("4. Удалить студентов с тремя двойками");
                Console.WriteLine("5. Показать отличников");
                Console.WriteLine("6. Показать средний балл по группам");
                Console.WriteLine("7. Показать количество студентов по курсам");
                Console.WriteLine("8. Протестировать студента");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddStudentToGroup();
                        break;
                    case "2":
                        AddGradeToStudent();
                        break;
                    case "3":
                        var studentsWithTwos = GetFirstYearStudentsWithThreeTwos();
                        Console.WriteLine("\nСтуденты с тремя двойками:");
                        foreach (var student in studentsWithTwos)
                        {
                            Console.WriteLine($"{student} - {FindGroupName(student)}");
                        }
                        break;
                    case "4":
                        int removed = RemoveFirstYearStudentsWithThreeTwos();
                        Console.WriteLine($"Удалено студентов: {removed}");
                        break;
                    case "5":
                        var excellentStudents = GetExcellentStudents();
                        Console.WriteLine("\nОтличники:");
                        foreach (var student in excellentStudents)
                        {
                            Console.WriteLine($"{student} - {FindGroupName(student)}");
                        }
                        break;
                    case "6":
                        var avgGrades = GetAverageGradeByGroups();
                        Console.WriteLine("\nСредний балл по группам:");
                        foreach (var item in avgGrades)
                        {
                            Console.WriteLine($"{item.Key}: {item.Value:F2}");
                        }
                        break;
                    case "7":
                        var studentsByCourse = GetStudentsCountByCourse();
                        Console.WriteLine("\nКоличество студентов по курсам:");
                        foreach (var item in studentsByCourse)
                        {
                            Console.WriteLine($"Курс {item.Key}: {item.Value} студентов");
                        }
                        break;
                    case "8":
                        if (StudentTester != null)
                        {
                            var institute = PickInstitute();
                            if (institute != null)
                            {
                                var group = PickGroup(institute);
                                if (group != null)
                                {
                                    var student = PickStudent(group);
                                    if (student != null)
                                    {
                                        Console.WriteLine("\n=== ТЕСТИРОВАНИЕ СТУДЕНТА ===");
                                        StudentTester(student);
                                    }
                                }
                            }
                        }
                        break;
                    case "0":
                        Console.WriteLine("Выход из программы...");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DataManager manager = new DataManager();
            manager.Run();
        }
    }
}