using System.Diagnostics.Metrics;

namespace GuessTheNumber
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<int> secretNumbers = new List<int>();
        Random rng = new Random();

        // 假設 secretNumbers 是我的 List<int>

        private void 開始遊戲_Click(object sender, EventArgs e)
        {
            secretNumbers.Clear();
            listBox1.Items.Add("--- 新遊戲開始！請猜四個不重複的數字 ---");

            while (secretNumbers.Count < 4)
            {
                var N = rng.Next(0, 10);
                if (!secretNumbers.Contains(N))
                    secretNumbers.Add(N);
            }
            //listBox1.Items.Add($"秘密數字 (測試用): {string.Join("", secretNumbers)}");
        }

        private void 檢查答案_Click(object sender, EventArgs e)
        {
            //假設玩家的數字已經轉換成 playerGuess List<int>
            //宣告 countA = 0
            //使用 for 迴圈 i 從 0 到 3(共四次)
            //如果(playerGuess[i] == secretNumbers[i])
            //countA += 1
            //額外思考：如何標記這些數字已經被算進 A 了？

            List<int> playerGuess = new List<int>();
            bool[] secretUsed = new bool[4];
            bool[] playerUsed = new bool[4];
            var guesText = textBox1.Text;
            playerGuess = guesText.Select(x => int.Parse(x.ToString())).ToList();
            var countA = 0;
            for (int i = 0; i < 4; i++)
            {
                if (playerGuess[i] == secretNumbers[i])
                {
                    countA += 1;
                    secretUsed[i] = true;
                    playerUsed[i] = true;
                }
            }
            var countB = 0;
            for (int i = 0; i < 4; i++)
            {
                if (!playerUsed[i])
                {
                    for (int j = 0; j < 4; j++)
                    {
                        if (!secretUsed[j] && playerGuess[i] == secretNumbers[j])
                        {
                            countB += 1;
                            secretUsed[j] = true;
                            break;
                        }
                    }
                }
            }
            string result = $"{countA}A{countB}B";
            string history = $"猜測: {guesText} -> {result}";
            listBox1.Items.Add(history);
            // 清空輸入框
            textBox1.Clear();

            if (countA == 4)
            {
                listBox1.Items.Add("恭喜你！成功猜中秘密數字！遊戲結束！");
                // TODO: 可能需要在這裡禁用輸入框和「檢查答案」按鈕，
                //       直到玩家按下「開始遊戲」為止。
            }
        }

        private void 看答案_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"秘密數字 (測試用): {string.Join("", secretNumbers)}");
        }

        private void 放棄重來_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            listBox1.Items.Clear();
        }
    }
}

