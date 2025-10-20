namespace WordChange
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * Console Application
    使用 Console.ReadLine() 讀取一個整數 max
    (至少大於 90)，
            在螢幕上用 WriteLine 分行顯示
   1~ max，
            其中可被 3 整除者替換為 Build，可被
   5 整除者替換為 School，可以被 3 和 5 同時整
   除者替換為 Dann。
            
            先生成1-max資料，走where(先挑%15==0 =>改 Dann、挑%3==0 =>改 Build、挑%5==0 =>改 School))
            印出單行資料
             */                        
            int maxValue;
            while (true)
            {
                Console.WriteLine("請輸入一個大於90的整數:");
                var input = Console.ReadLine();
                if (int.TryParse(input, out maxValue))
                {
                    if (maxValue > 90)
                    {
                        break;
                    }
                    else
                    {
                        Console.Write("輸入無效！");
                    }
                }
            }
            for (int n = 1; n <= maxValue; n++)
            {
                if (n % 15 == 0)
                {
                    Console.WriteLine("Dann");
                }
                else if (n % 3 == 0)
                {
                    Console.WriteLine("Build");
                }
                else if (n % 5 == 0)
                {
                    Console.WriteLine("School");
                }
                else
                {
                    Console.WriteLine($"{n}");
                }
            }
        }
    }
}
