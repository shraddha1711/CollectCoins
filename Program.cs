using System;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Collect Coins");
          Console.WriteLine("Enter The Number of coins");
        int n = Convert.ToInt32(Console.ReadLine());
           Console.WriteLine("Enter The coins");
        int[] coins = new int[n];
        for(int i = 0; i < n; i++)
        {
            coins[i] = Convert.ToInt32(Console.ReadLine());
        }
         Console.WriteLine("Size Of tiles");
         //int sum=0;
         int sum = coins.Sum();
        //  for(int i = 0; i < n; i++)
        // {
        //     sum+=coins[i];
        // }
        //  foreach(int coin in coins)
        // {
        //     sum+= coin;
        // }

        Console.WriteLine($"Totoal Coins Collected : {sum}");
    }
}
