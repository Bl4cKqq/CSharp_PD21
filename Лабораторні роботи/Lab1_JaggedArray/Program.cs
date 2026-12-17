using System;
using System.Text;

namespace Lab1_JaggedArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            GradeAnalyzer analyzer = new GradeAnalyzer();
            int[][] streamGrades = analyzer.GenerateStreamGrades();
            analyzer.PrintReport(streamGrades);
        }
    }
}
