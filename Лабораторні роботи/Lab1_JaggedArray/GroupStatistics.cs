namespace Lab1_JaggedArray
{
    public class GroupStatistics
    {
        public int StudentCount { get; }
        public double Average { get; }
        public int Min { get; }
        public int Max { get; }

        public GroupStatistics(int studentCount, double average, int min, int max)
        {
            StudentCount = studentCount;
            Average = average;
            Min = min;
            Max = max;
        }
    }
}
