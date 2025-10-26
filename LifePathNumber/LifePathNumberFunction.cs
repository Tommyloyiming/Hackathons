using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LifePathNumber
{
    internal class LifePathNumberFunction
    {


        public static int CalculateLifePathNumber(DateTime birthDate)
        {
            // 計算邏輯將在這裡發生！
            // 1. 取得所有數字並加總 (Year, Month, Day)
            // 2. 判斷總和是否大於 9
            // 3. 如果大於 9，重複將總和拆解再加總
            // 4. 回傳最終的個位數結果           
            var year = birthDate.Year;
            var month = birthDate.Month;
            var day = birthDate.Day;
            string dateYear = year.ToString();
            string dateMonth = month.ToString();
            string dateDay = day.ToString();

            // 第一次加總 (Sum 1)
            int dateSum = SumChars(dateYear) + SumChars(dateMonth) + SumChars(dateDay);
            while (dateSum > 9)
            {
                dateSum = SumChars(dateSum.ToString());
            }
            return dateSum;
        }
        private static int SumChars(string numberString)
        {
            int sum = 0;
            foreach (char c in numberString)
            {
                sum = sum + (c - '0');
            }
            return sum;
        }

        public static string GetConstellation(int month, int day)
        {
            string dataConstellation = "";
            switch (month)
            {
                case 1://1月
                    if (day <= 19)
                    {
                        dataConstellation = "Capricorn摩羯座";
                    }
                    else
                    {
                        dataConstellation = "Aquarius水瓶座";
                    }
                    break;
                case 2://2月
                    if (day <= 18)
                    {
                        dataConstellation = "Aquarius水瓶座";
                    }
                    else
                    {
                        dataConstellation = "Pisces雙魚座";
                    }
                    break;
                case 3://3月
                    if (day <= 20)
                    {
                        dataConstellation = "Pisces雙魚座";
                    }
                    else
                    {
                        dataConstellation = "Aries牡羊座";
                    }
                    break;
                case 4://4月
                    if (day <= 19)
                    {
                        dataConstellation = "Aries牡羊座";
                    }
                    else
                    {
                        dataConstellation = "Taurus金牛座";
                    }
                    break;
                case 5://5月
                    if (day <= 20)
                    {
                        dataConstellation = "Taurus金牛座";
                    }
                    else
                    {
                        dataConstellation = "Gemini雙子座";
                    }
                    break;
                case 6://6月
                    if (day <= 20)
                    {
                        dataConstellation = "Gemini雙子座";
                    }
                    else
                    {
                        dataConstellation = "Cancer巨蟹座";
                    }
                    break;
                case 7://7月
                    if (day <= 22)
                    {
                        dataConstellation = "Cancer巨蟹座";
                    }
                    else
                    {
                        dataConstellation = "Leo獅子座";
                    }
                    break;
                case 8://8月
                    if (day <= 22)
                    {
                        dataConstellation = "Leo獅子座";
                    }
                    else
                    {
                        dataConstellation = "Virgo處女座";
                    }
                    break;
                case 9://9月
                    if (day <= 22)
                    {
                        dataConstellation = "Virgo處女座";
                    }
                    else
                    {
                        dataConstellation = "Libra天秤座";
                    }
                    break;
                case 10://10月
                    if (day <= 22)
                    {
                        dataConstellation = "Libra天秤座";
                    }
                    else
                    {
                        dataConstellation = "Scorpio天蠍座";
                    }
                    break;
                case 11://11月
                    if (day <= 21)
                    {
                        dataConstellation = "Scorpio天蠍座";
                    }
                    else
                    {
                        dataConstellation = "Sagittarius射手座";
                    }
                    break;
                case 12://12月
                    if (day <= 21)
                    {
                        dataConstellation = "Sagittarius射手座";
                    }
                    else
                    {
                        dataConstellation = "Capricorn摩羯座";
                    }
                    break;
            }
            return dataConstellation;
        }

        public static Dictionary<string, Dictionary<int, string>> ConstellationDescriptions;
        public static void LoadDataFromFile(string filePath)
        {
            //(步驟一)：定義字典與讀取所有行
            filePath = "生命靈數.txt";
            ConstellationDescriptions = new Dictionary<string, Dictionary<int, string>>();

            // 讀取所有行 (為實際的檔案路徑)
            string[] lines = File.ReadAllLines(filePath);

            //// ⭐ 檔案讀取驗證測試 ⭐
            //// 如果你的應用程式是 Windows Forms，用 MessageBox 比較方便
            //MessageBox.Show($"成功讀取檔案！總共 {lines.Length} 行數據。");
            //// 如果 lines.Length 是一個合理的數字（例如 100 左右），表示路徑正確且讀取成功！

            // 用一個變數來追蹤當前正在處理哪個星座            
            string currentConstellation = null;            

            // 遍歷每一行文字
            foreach (string line in lines)
            {                
                // "忽略空行" 總結這句語法：
                //「如果當前這行(line) 是空的、無內容的，那麼請停止處理這行，直接跳到下一行繼續處理。」
                if (string.IsNullOrWhiteSpace(line)) continue;

                // 判斷這一行是「星座標題」還是「靈數描述」
                // (步驟二)：判斷並解析「星座標題」
                if (line.Trim().StartsWith("【"))
                {
                    // 移除前後的 【】 和空格 (及後面英文)
                    string tempConstellation = line.Trim().Replace("【", "").Replace("】", "").Trim();

                    // ⭐ 新增：使用空格 Split，並只取第一個部分 (例如：從 "Aries牡羊座 Aries" 中只取 "Aries牡羊座")
                    // 這樣 Key 就會和 GetConstellation 的回傳值一致了！
                    currentConstellation = tempConstellation.Split(' ')[0].Trim();

                    // 為新的星座名稱建立一個內層字典
                    ConstellationDescriptions.Add(currentConstellation, new Dictionary<int, string>());
                    // 跳過這一行，處理下一行
                    continue;
                }
                // (步驟三)：判斷並解析「靈數描述」
                if (currentConstellation != null && line.Contains("生命靈數"))
                {
                    // 將字串以「：」分割成兩部分：標題和描述
                    string[] parts = line.Split('：');

                    // parts[0] = "　　生命靈數1" (包含靈數)
                    // parts[1] = "你是個主觀很強的人，只想著自己想做的事。" (描述)

                    if (parts.Length == 2)
                    {
                        // A. 解析靈數 (Key)
                        // 從 "　　生命靈數1" 中，提取出數字 1
                        string numberPart = parts[0].Replace("　　生命靈數", "").Trim();
                        int lifePathNumber = int.Parse(numberPart);

                        // B. 解析描述 (Value)
                        string description = parts[1].Trim();

                        // C. 存入字典！
                        ConstellationDescriptions[currentConstellation].Add(lifePathNumber, description);
                    }
                }
            }
            //// ⭐ 字典結構驗證測試 ⭐
            //if (ConstellationDescriptions.ContainsKey("Aries牡羊座"))
            //{
            //    // 檢查是否有牡羊座這個 Key
            //    int count = ConstellationDescriptions["Aries牡羊座"].Count;
            //    // 檢查牡羊座這個字典裡是否有 9 筆數據
            //    MessageBox.Show($"牡羊座資料解析成功！共有 {count} 筆靈數描述。");
            //}
            //else
            //{
            //    MessageBox.Show("字典中找不到牡羊座的資料，請檢查解析邏輯！");
            //}
        }
    }
}



