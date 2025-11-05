using System;

class Program
{
    static void Main()
    {
        int[] prices = { 7, 1, 5, 3, 6, 4 };

        int maxProfit = GetMaxProfit(prices);

        Console.WriteLine("Maximum Profit: " + maxProfit);
    }

    static int GetMaxProfit(int[] prices)
    {
        if (prices.Length == 0)
            return 0;

        int minPrice = prices[0];
        int maxProfit = 0;

        for (int i = 1; i < prices.Length; i++)
        {
            int price = prices[i];
            int profit = price - minPrice;

            
            if (profit > maxProfit)
            {
                maxProfit = profit;
            }

           
            if (price < minPrice)
            {
                minPrice = price;
            }
        }

        return maxProfit;
    }
}