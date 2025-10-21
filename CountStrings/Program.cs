using System.Collections.Generic;

namespace CountStrings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("輸入一個有意義的英文敘述字串,要有空格區隔：");
            
            //這是所有可能的切割符號
            // C# 的 Split 有一個接受 char[] 的多載（Overload）
            char[] delimiters = { ' ', ',', '.', '?', '!' };
            // 你的分隔符號列表
            string rawSentence = Console.ReadLine(); // 先讀取整個句子

            // 使用多個分隔符號並移除空項目
            string[] cleanWords = rawSentence.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            // 1. 初始化字典
            Dictionary<string, int> wordCounts = new Dictionary<string, int>();

            // 假設已經成功地切割並將結果放在 cleanWords 陣列中
            // string[] cleanWords = ...

            foreach (string rawWord in cleanWords)
            {
                // 2. 標準化：轉為小寫，作為字典的 Key
                string cleanKey = rawWord.ToLower();

                // 3. 實作計數邏輯：
                if (wordCounts.ContainsKey(cleanKey))
                {
                    // 動作 A：如果存在，讓該單字的計數加 1
                    // 可以寫成 wordCounts[cleanKey] = wordCounts[cleanKey] + 1;
                    // 簡潔寫法：
                    wordCounts[cleanKey]++;
                }
                else
                {
                    // 動作 B：如果不存在，將該單字加入字典，並設定計數為 1
                    wordCounts.Add(cleanKey, 1);
                }
            }

            // 字典TryGetValue簡潔寫法：
            //foreach (string rawWord in cleanWords)
            //{
            //    string cleanKey = rawWord.ToLower();

            //    // 嘗試獲取 cleanKey 的值。
            //    // 如果存在，count 變數會得到當前的 Value，且 TryGetValue 回傳 true
            //    // 如果不存在，count 變數會是預設值 0，且 TryGetValue 回傳 false
            //    if (wordCounts.TryGetValue(cleanKey, out int count))
            //    {
            //        // Key 存在，count 是當前值，直接對 Key 賦予 新值 (count + 1)
            //        wordCounts[cleanKey] = count + 1;
            //    }
            //    else
            //    {
            //        // Key 不存在，新增並設為 1
            //        wordCounts.Add(cleanKey, 1);
            //    }
            //}

            // ... 接下來就是輸出結果
            // 遍歷 wordCounts 字典中的每一個 KeyValuePair            
            Console.WriteLine("--- 統計結果 ---");
            foreach (KeyValuePair<string, int> pair in wordCounts)
            {
                // 使用字串內插，輸出格式為 "單字 : 數量"
                // 例如： "to : 2"
                Console.WriteLine($"{pair.Key} : {pair.Value}");
            }
        }
    }
}
