using System;

namespace Lab1_JaggedArray
{
    public class GradeAnalyzer
    {
        private readonly Random _random = new Random();

        public int[][] GenerateStreamGrades(
            int minGroups = 3,
            int maxGroups = 5,
            int minStudents = 10,
            int maxStudents = 30,
            int minGrade = 50,
            int maxGrade = 100)
        {
            int groupCount = _random.Next(minGroups, maxGroups + 1);
            int[][] streamGrades = new int[groupCount][];

            for (int i = 0; i < groupCount; i++)
            {
                int studentCount = _random.Next(minStudents, maxStudents + 1);
                streamGrades[i] = new int[studentCount];

                for (int j = 0; j < studentCount; j++)
                {
                    streamGrades[i][j] = _random.Next(minGrade, maxGrade + 1);
                }
            }

            return streamGrades;
        }

        public GroupStatistics CalculateGroupStatistics(int[] groupGrades)
        {
            if (groupGrades == null || groupGrades.Length == 0)
            {
                throw new ArgumentException("Масив оцінок групи не може бути порожнім.", nameof(groupGrades));
            }

            int sum = 0;
            int min = groupGrades[0];
            int max = groupGrades[0];

            foreach (int grade in groupGrades)
            {
                sum += grade;
                if (grade < min) min = grade;
                if (grade > max) max = grade;
            }

            double average = (double)sum / groupGrades.Length;
            return new GroupStatistics(groupGrades.Length, average, min, max);
        }

        public GroupStatistics CalculateStreamStatistics(int[][] streamGrades)
        {
            if (streamGrades == null || streamGrades.Length == 0)
            {
                throw new ArgumentException("Зубчастий масив потоку не може бути порожнім.", nameof(streamGrades));
            }

            int totalStudents = 0;
            int totalSum = 0;
            int streamMin = int.MaxValue;
            int streamMax = int.MinValue;

            foreach (int[] group in streamGrades)
            {
                if (group == null || group.Length == 0)
                {
                    continue;
                }

                foreach (int grade in group)
                {
                    totalSum += grade;
                    totalStudents++;

                    if (grade < streamMin) streamMin = grade;
                    if (grade > streamMax) streamMax = grade;
                }
            }

            if (totalStudents == 0)
            {
                throw new InvalidOperationException("На потоці немає жодної оцінки.");
            }

            double streamAverage = (double)totalSum / totalStudents;
            return new GroupStatistics(totalStudents, streamAverage, streamMin, streamMax);
        }

        public void PrintReport(int[][] streamGrades)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("       АНАЛІЗ ОЦІНОК СТУДЕНТІВ ПОТОКУ (ЗУБЧАСТИЙ МАСИВ)     ");
            Console.WriteLine("============================================================");
            Console.WriteLine($"Кількість груп на потоці: {streamGrades.Length}\n");

            for (int i = 0; i < streamGrades.Length; i++)
            {
                int[] group = streamGrades[i];
                GroupStatistics stats = CalculateGroupStatistics(group);

                Console.WriteLine($"--- Група #{i + 1} (студентів: {stats.StudentCount}) ---");
                Console.Write("Оцінки: ");
                for (int j = 0; j < group.Length; j++)
                {
                    Console.Write(j < group.Length - 1 ? $"{group[j]}, " : $"{group[j]}");
                }
                Console.WriteLine();
                Console.WriteLine($"  Середній бал:       {stats.Average:F2}");
                Console.WriteLine($"  Мінімальна оцінка:  {stats.Min}");
                Console.WriteLine($"  Максимальна оцінка: {stats.Max}\n");
            }

            GroupStatistics streamStats = CalculateStreamStatistics(streamGrades);
            Console.WriteLine("============================================================");
            Console.WriteLine("               ПІДСУМОК ПО ВСЬОМУ ПОТОКУ                    ");
            Console.WriteLine("============================================================");
            Console.WriteLine($"  Загальна кількість студентів: {streamStats.StudentCount}");
            Console.WriteLine($"  Середній бал потоку:          {streamStats.Average:F2}");
            Console.WriteLine($"  Мінімальна оцінка на потоці:  {streamStats.Min}");
            Console.WriteLine($"  Максимальна оцінка на потоці: {streamStats.Max}");
            Console.WriteLine("============================================================");
        }
    }
}
