namespace LifePathNumber
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LifePathNumberFunction.LoadDataFromFile("生命靈數.txt");
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
        private void 分析結果_Click(object sender, EventArgs e)
        {
            // 從介面取得日期值
            DateTime selectedDate = dateTimePicker1.Value;
            // 將日期值當作參數傳入，並取得計算結果
            int finalLifePathNumber = LifePathNumberFunction.CalculateLifePathNumber(selectedDate);

            int month = selectedDate.Month;
            int day = selectedDate.Day;
            string constellation = LifePathNumberFunction.GetConstellation(month, day);

            string description = "查無資料，請檢查檔案！";
            if (LifePathNumberFunction.ConstellationDescriptions.ContainsKey(constellation))
            {
                var innerDict = LifePathNumberFunction.ConstellationDescriptions[constellation];

                if (innerDict.ContainsKey(finalLifePathNumber))
                {
                    description = innerDict[finalLifePathNumber];
                }
            }
            label3.Text = "你的星座是：" + constellation;
            label1.Text = "你的生命靈數是：" + finalLifePathNumber.ToString() + description;
        }
    }
}
