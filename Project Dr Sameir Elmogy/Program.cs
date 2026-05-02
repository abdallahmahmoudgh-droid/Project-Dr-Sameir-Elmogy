using System;

class ProjectDrSameirElmogy
{
    static void Main()
    {

        double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };
        int n = data.Length;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (data[j] > data[j + 1])
                {
                    double temp = data[j];
                    data[j] = data[j + 1];
                    data[j + 1] = temp;
                }
            }
        }

        double sum = 0;
        foreach (double val in data) sum += val;
        double mean = sum / n;

        double mode = data[0];
        int maxCount = 0;
        for (int i = 0; i < n; i++)
        {
            int count = 0;
            for (int j = 0; j < n; j++)
            {
                if (data[j] == data[i]) count++;
            }
            if (count > maxCount)
            {
                maxCount = count;
                mode = data[i];
            }
        }

        double median = CalculatePercentile(data, 50);

       
        double p20 = CalculatePercentile(data, 20);

        double q3 = CalculatePercentile(data, 75);
        double q1 = CalculatePercentile(data, 25);

        double sumSqDiff = 0;
        foreach (double val in data) sumSqDiff += (val - mean) * (val - mean);
        double variance = sumSqDiff / n;

        double stdDev = Math.Sqrt(variance);

        double range = data[n - 1] - data[0];

        double iqr = q3 - q1;

        double sumDiv = 0;
        foreach (double val in data) sumDiv += (val - mean);

        Console.WriteLine("--- Statistics Report ---");
        Console.WriteLine($" Mean: {mean:F2}");
        Console.WriteLine($" Mode: {mode}");
        Console.WriteLine($" Median: {median}");
        Console.WriteLine($" Variance: {variance:F2}");
        Console.WriteLine($" P20: {p20}");
        Console.WriteLine($" Third Quartile: {q3}");
        Console.WriteLine($" Range: {range}");
        Console.WriteLine($" IQR: {iqr}");
        Console.WriteLine($" Std Deviation: {stdDev:F2}");
        Console.WriteLine($" Sum of Deviations: {sumDiv:F10}");

        Console.WriteLine("\n--- Outlier Check ---");
        double lowerFence = q1 - (1.5 * iqr);
        double upperFence = q3 + (1.5 * iqr);

        foreach (double val in data)
        {
            string status = (val < lowerFence || val > upperFence) ? "Outlier" : "Normal";
            Console.WriteLine($"{val} -> {status}");
        }
    }

    static double CalculatePercentile(double[] sortedData, double percentile)
    {
        double rank = (percentile / 100.0) * (sortedData.Length - 1);
        int index = (int)rank;
        double fraction = rank - index;

        if (index + 1 < sortedData.Length)
            return sortedData[index] + (fraction * (sortedData[index + 1] - sortedData[index]));

        return sortedData[index];
    }
}