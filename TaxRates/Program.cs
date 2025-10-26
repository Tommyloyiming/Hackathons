namespace TaxRates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 假設我有一個變數叫 income (decimal 型別)
            // 假設我有一個變數叫 tax (decimal 型別)，初始值為 0
            while (true)
            {
                Console.WriteLine("請輸入你的收入(輸入'Q'離開)：");
                string input = Console.ReadLine();
                if (input.ToUpper() == "Q")
                {
                    break;
                }
                decimal income;
                if (decimal.TryParse(input, out income))
                {
                    decimal tax = 0;
                    if (income <= 540000m)
                    {
                        tax = income * 0.05m;
                    }
                    else if (income <= 1210000m)
                    {
                        tax = (income - 540000m) * 0.12m + 27000m;
                    }
                    else if (income <= 2420000m)
                    {
                        tax = (income - 1210000m) * 0.2m + 107400m;
                    }
                    else if (income <= 4530000m)
                    {
                        tax = (income - 2420000m) * 0.3m + 349400m;
                    }
                    else if (income <= 10310000m)
                    {
                        tax = (income - 4530000m) * 0.4m + 982400m;
                    }
                    else
                    {
                        tax = (income - 10310000m) * 0.5m + 3294400m;
                    }
                    Console.WriteLine($"你的今年稅費為{tax}元");
                }
                else
                {
                    Console.WriteLine("無效的輸入，請輸入有效的數字或Q離開");
                }
            }
            Console.WriteLine("計算已結束，感謝您的使用!");
        }
    }
}
