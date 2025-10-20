namespace TemperatureConverter
{
    public partial class Form1 : Form
    {
        private TemperatureConversion _temperatureConversion;
        public Form1()
        {
            InitializeComponent();
            _temperatureConversion = new TemperatureConversion();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void HandleNumButtonClick(object sender, EventArgs e)
        {
            Button chickedButton = (Button)sender;
            var buttonvaluetext = chickedButton.Text;
            textBox1.Text = textBox1.Text + buttonvaluetext;
        }
        private void 清除_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            label1.Text = "";
        }
        private void 轉換_Click(object sender, EventArgs e)
        {
            var TemperatureConversion = new TemperatureConversion();
            double.TryParse(textBox1.Text, out double inputValue);
            var result = 0.0;
            if (攝氏轉換為華氏.Checked) 
            {
                result = TemperatureConversion.ToFahrenheit(inputValue);
                label1.Text = $"結果{inputValue:F2}℃={result:F2}℉";
            }
            else if (華氏轉換為攝氏.Checked)
            {
                result = TemperatureConversion.ToCelsius(inputValue);
                label1.Text = $"結果{inputValue:F2}℉={result:F2}℃";
            }
            else
            {
                label1.Text = "請選擇轉換模式！";
                return;
            }            
        }       
    }
}
