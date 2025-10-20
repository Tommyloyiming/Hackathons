namespace TemperatureConverter
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textBox1 = new TextBox();
            轉換 = new Button();
            清除 = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            攝氏轉換為華氏 = new RadioButton();
            華氏轉換為攝氏 = new RadioButton();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button9 = new Button();
            button8 = new Button();
            button7 = new Button();
            button10 = new Button();
            button0 = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(467, 301);
            label1.Name = "label1";
            label1.Size = new Size(64, 23);
            label1.TabIndex = 0;
            label1.Text = "結果：";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(456, 98);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(229, 30);
            textBox1.TabIndex = 1;
            // 
            // 轉換
            // 
            轉換.BackColor = SystemColors.ActiveBorder;
            轉換.Location = new Point(454, 167);
            轉換.Name = "轉換";
            轉換.Size = new Size(103, 35);
            轉換.TabIndex = 2;
            轉換.Text = "轉換";
            轉換.UseVisualStyleBackColor = false;
            轉換.Click += 轉換_Click;
            // 
            // 清除
            // 
            清除.BackColor = SystemColors.ActiveBorder;
            清除.Location = new Point(582, 167);
            清除.Name = "清除";
            清除.Size = new Size(103, 35);
            清除.TabIndex = 3;
            清除.Text = "清除";
            清除.UseVisualStyleBackColor = false;
            清除.Click += 清除_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ControlDark;
            button1.Location = new Point(236, 79);
            button1.Name = "button1";
            button1.Size = new Size(37, 36);
            button1.TabIndex = 4;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = false;
            button1.Click += HandleNumButtonClick;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ControlDark;
            button2.Location = new Point(291, 79);
            button2.Name = "button2";
            button2.Size = new Size(37, 36);
            button2.TabIndex = 5;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = false;
            button2.Click += HandleNumButtonClick;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ControlDark;
            button3.Location = new Point(347, 79);
            button3.Name = "button3";
            button3.Size = new Size(37, 36);
            button3.TabIndex = 6;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = false;
            button3.Click += HandleNumButtonClick;
            // 
            // 攝氏轉換為華氏
            // 
            攝氏轉換為華氏.AutoSize = true;
            攝氏轉換為華氏.Location = new Point(12, 5);
            攝氏轉換為華氏.Name = "攝氏轉換為華氏";
            攝氏轉換為華氏.Size = new Size(161, 27);
            攝氏轉換為華氏.TabIndex = 15;
            攝氏轉換為華氏.TabStop = true;
            攝氏轉換為華氏.Text = "攝氏轉換為華氏";
            攝氏轉換為華氏.UseVisualStyleBackColor = true;            
            // 
            // 華氏轉換為攝氏
            // 
            華氏轉換為攝氏.AutoSize = true;
            華氏轉換為攝氏.Location = new Point(12, 36);
            華氏轉換為攝氏.Name = "華氏轉換為攝氏";
            華氏轉換為攝氏.Size = new Size(161, 27);
            華氏轉換為攝氏.TabIndex = 16;
            華氏轉換為攝氏.TabStop = true;
            華氏轉換為攝氏.Text = "華氏轉換為攝氏";
            華氏轉換為攝氏.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.ControlDark;
            button6.Location = new Point(347, 121);
            button6.Name = "button6";
            button6.Size = new Size(37, 36);
            button6.TabIndex = 19;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = false;
            button6.Click += HandleNumButtonClick;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.ControlDark;
            button5.Location = new Point(291, 121);
            button5.Name = "button5";
            button5.Size = new Size(37, 36);
            button5.TabIndex = 18;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = false;
            button5.Click += HandleNumButtonClick;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.ControlDark;
            button4.Location = new Point(236, 121);
            button4.Name = "button4";
            button4.Size = new Size(37, 36);
            button4.TabIndex = 17;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = false;
            button4.Click += HandleNumButtonClick;
            // 
            // button9
            // 
            button9.BackColor = SystemColors.ControlDark;
            button9.Location = new Point(347, 163);
            button9.Name = "button9";
            button9.Size = new Size(37, 36);
            button9.TabIndex = 22;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = false;
            button9.Click += HandleNumButtonClick;
            // 
            // button8
            // 
            button8.BackColor = SystemColors.ControlDark;
            button8.Location = new Point(291, 163);
            button8.Name = "button8";
            button8.Size = new Size(37, 36);
            button8.TabIndex = 21;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = false;
            button8.Click += HandleNumButtonClick;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.ControlDark;
            button7.Location = new Point(236, 163);
            button7.Name = "button7";
            button7.Size = new Size(37, 36);
            button7.TabIndex = 20;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = false;
            button7.Click += HandleNumButtonClick;
            // 
            // button10
            // 
            button10.BackColor = SystemColors.ControlDark;
            button10.Location = new Point(291, 205);
            button10.Name = "button10";
            button10.Size = new Size(37, 36);
            button10.TabIndex = 24;
            button10.Text = ".";
            button10.UseVisualStyleBackColor = false;
            button10.Click += HandleNumButtonClick;
            // 
            // button0
            // 
            button0.BackColor = SystemColors.ControlDark;
            button0.Location = new Point(236, 205);
            button0.Name = "button0";
            button0.Size = new Size(37, 36);
            button0.TabIndex = 23;
            button0.Text = "0";
            button0.UseVisualStyleBackColor = false;
            button0.Click += HandleNumButtonClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(攝氏轉換為華氏);
            panel1.Controls.Add(華氏轉換為攝氏);
            panel1.Location = new Point(23, 79);
            panel1.Name = "panel1";
            panel1.Size = new Size(176, 102);
            panel1.TabIndex = 25;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(button10);
            Controls.Add(button0);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(清除);
            Controls.Add(轉換);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Button 轉換;
        private Button 清除;
        private Button button1;
        private Button button2;
        private Button button3;
        private RadioButton 攝氏轉換為華氏;
        private RadioButton 華氏轉換為攝氏;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button9;
        private Button button8;
        private Button button7;
        private Button button10;
        private Button button0;
        private Panel panel1;
    }
}
