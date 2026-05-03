class Program
{
    static double Percentile(int[] sortedData, double percentile)
    {
        double position = (percentile / 100.0) * (sortedData.Length + 1);

        if (position < 1)
            return sortedData[0];

        if (position >= sortedData.Length)
            return sortedData[sortedData.Length - 1];

        int lowerIndex = (int)position - 1;
        double fraction = position - Math.Floor(position);

        return sortedData[lowerIndex] +
               fraction * (sortedData[lowerIndex + 1] - sortedData[lowerIndex]);
    }

    static void Main()
    {
        int[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        Array.Sort(data);

        int n = data.Length;

        double mean = data.Average(); 

        var mode = data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First().Key;

        double median = Percentile(data, 50);

        double variance = data.Select(x => Math.Pow(x - mean, 2)).Sum() / n;

        double standardDeviation = Math.Sqrt(variance);

        double P20 = Percentile(data, 20);
        double P50 = Percentile(data, 50);

        double Q1 = Percentile(data, 25);
        double Q2 = median;
        double Q3 = Percentile(data, 75);

        int range = data.Max() - data.Min();

        double IQR = Q3 - Q1;

        int sum = data.Sum();

        Console.WriteLine("Sorted Data:");
        Console.WriteLine(string.Join(", ", data));
        Console.WriteLine("\n--- Statistical Results ---");
        Console.WriteLine("1) Mean = " + mean);
        Console.WriteLine("2) Mode = " + mode);
        Console.WriteLine("3) Median = " + median);
        Console.WriteLine("4) Variance = " + variance);
        Console.WriteLine("5) P20 = " + P20);
        Console.WriteLine("6) P50 = " + P50);
        Console.WriteLine("7) First Quartile (Q1) = " + Q1);
        Console.WriteLine("8) Second Quartile (Q2) = " + Q2);
        Console.WriteLine("9) Third Quartile (Q3) = " + Q3);
        Console.WriteLine("10) Range = " + range);
        Console.WriteLine("11) Interquartile Range (IQR) = " + IQR);
        Console.WriteLine("12) Standard Deviation = " + standardDeviation);
        Console.WriteLine("13) Summation of Values = " + sum);

        double lowerFence = Q1 - (1.5 * IQR);
        double upperFence = Q3 + (1.5 * IQR);

        Console.WriteLine("\n--- Outlier Detection ---");
        Console.WriteLine("Lower Fence = " + lowerFence);
        Console.WriteLine("Upper Fence = " + upperFence);

        foreach (int number in data)
        {
            if (number < lowerFence || number > upperFence)
            {
                Console.WriteLine(number + " is an Outlier");
            }
            else
            {
                Console.WriteLine(number + " is NOT an Outlier");
            }
        }

        Console.ReadLine();
    }
}