namespace Mission2;

public class Simulation
{
    public static int[] SimulateRolls(int number_of_rolls)
    {
        // Declare an array
        int[] results =  new int[number_of_rolls];
        int size = 6;
        var rng = new Random();
        
        //Create a loop for the number of rolls
        for (int i = 0; i < number_of_rolls; i++)
        {
            int die1 = rng.Next(1, size + 1);
            int die2 = rng.Next(1, size + 1);

            results[i] = die1 + die2;
        }
        // Simulate the roll
        // Store roll value in array
        // Return array to program class
        return results;
    }
}