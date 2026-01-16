// See https://aka.ms/new-console-template for more information

using Mission2;

internal class Program
{
    public static void Main(string[] args)
    {
        // Ask the user how many times they would like to roll    
        System.Console.WriteLine("How many times would you like to roll the dice?");
        
        // Read the users response and store in number_of_rolls
        int number_of_rolls = int.Parse(System.Console.ReadLine());
        
        // Pass number_of_rolls to simulation class and store results
        int[] results = Simulation.SimulateRolls(number_of_rolls);
        
        // Prepare histogram counts
        int minTotal = 2;   // smallest possible total with two dice
        int maxTotal = 12;  // largest possible total with two dice
        int[] counts = new int[maxTotal + 1]; // use index = total

        // Count occurrences of each total
        foreach (var total in results)
            counts[total]++;

        // Print histogram
        System.Console.WriteLine("\nHistogram of totals:");
        for (int i = minTotal; i <= maxTotal; i++)
        {
            int percentage = (int)((counts[i] * 100.0) / number_of_rolls);
            System.Console.Write($"{i}: ");
            System.Console.WriteLine(new string('*', percentage));
        }
        
    }
    
}