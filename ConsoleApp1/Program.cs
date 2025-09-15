// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
using System;
namespace Lab1_Variant7
{
    public class Test
    {
        private string _disciplineName;
        public Test(string disciplineName)
        {
            _disciplineName = disciplineName;
        }
        public string DisciplineName
        {
            get { return _disciplineName; }
            set { _disciplineName = value; }
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Испытание по дисциплине: {DisciplineName}");
        }
    }
    public class Quiz : Test
    {
        private int _numberOfQuestions;
        public Quiz(string disciplineName, int numberOfQuestions) : base(disciplineName)
        {
            _numberOfQuestions = numberOfQuestions;
        }
        public int NumberOfQuestions
        {
            get { return _numberOfQuestions; }
            set
            {
                if (value > 0)
                    _numberOfQuestions = value;
            }
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип: Тест. Количество вопросов: {NumberOfQuestions}");
        }
    }
    public class Exam : Quiz
    {
        private int _durationMinutes;
        public Exam(string disciplineName, int numberOfQuestions, int durationMinutes)
        : base(disciplineName, numberOfQuestions)
        {
            _durationMinutes = durationMinutes;
        }
        public int DurationMinutes
        {
            get { return _durationMinutes; }
            set { _durationMinutes = value; }
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo(); Console.WriteLine($"Формат: Экзамен. Продолжительность: {DurationMinutes} мин.");
        }
    }
    public class FinalExam : Exam
    {
        private bool _isStateExam;
        public FinalExam(string disciplineName, int numberOfQuestions, int durationMinutes, bool isStateExam)
        : base(disciplineName, numberOfQuestions, durationMinutes)
        {
            _isStateExam = isStateExam;
        }
        public bool IsStateExam
        {
            get { return _isStateExam; }
            set { _isStateExam = value; }
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            string examType = _isStateExam ? "Государственный экзамен" : "Выпускной экзамен ВУЗа"; Console.WriteLine($"Статус: {examType}.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Демонстрация иерархии классов"); Console.WriteLine("=============================================\n");
            Test generalTest = new Test("Общая подготовка");
            Quiz mathQuiz = new Quiz("Математика", 20);
            Exam programmingExam = new Exam("Программирование", 5, 120);
            FinalExam diplomaExam = new FinalExam("Базы данных", 4, 180, true);
            Console.WriteLine("1. Общее испытание:");
            generalTest.DisplayInfo();
            Console.WriteLine("\n2. Тест:");
            mathQuiz.DisplayInfo();
            Console.WriteLine("\n3. Экзамен:"); programmingExam.DisplayInfo();
            Console.WriteLine("\n4. Выпускной экзамен:"); diplomaExam.DisplayInfo();
            Console.WriteLine("\n\n5. Демонстрация полиморфизма:");
            Test[] allTests = { generalTest, mathQuiz, programmingExam, diplomaExam };
            foreach (var test in allTests)
            {
                test.DisplayInfo();
                Console.WriteLine("---");
            }
            Console.ReadLine();
        }
    }
}