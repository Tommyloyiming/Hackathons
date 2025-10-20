namespace CountStrings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("輸入一個有意義的英文敘述字串,要有空格區隔：");
            //string [] input = Console.ReadLine().Split();
            //char[] delimiters = { ' ', ',', '.', '?', '!' };
            //這是所有可能的切割符號
            // C# 的 Split 有一個接受 char[] 的多載（Overload）

            char[] delimiters = { ' ', ',', '.', '?', '!', '\t', '\n' }; 
            // 你的分隔符號列表
            string rawSentence = Console.ReadLine(); // 先讀取整個句子

            // 使用多個分隔符號並移除空項目
            string[] cleanWords = rawSentence.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);



            //foreach (string rawWord in input)
            //{
            //    // 這裡進行 Trim 和 ToLower
            //    // 這裡檢查是否為有效單字
            //}
        }
    }
}
