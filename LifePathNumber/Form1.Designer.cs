namespace LifePathNumber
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
            分析結果 = new Button();
            dateTimePicker1 = new DateTimePicker();
            請選擇生日 = new Label();
            關於你 = new Label();
            label3 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // 分析結果
            // 
            分析結果.Location = new Point(47, 278);
            分析結果.Name = "分析結果";
            分析結果.Size = new Size(261, 104);
            分析結果.TabIndex = 0;
            分析結果.Text = "分析結果";
            分析結果.UseVisualStyleBackColor = true;
            分析結果.Click += 分析結果_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(47, 125);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(300, 30);
            dateTimePicker1.TabIndex = 1;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // 請選擇生日
            // 
            請選擇生日.AutoSize = true;
            請選擇生日.Location = new Point(50, 56);
            請選擇生日.Name = "請選擇生日";
            請選擇生日.Size = new Size(100, 23);
            請選擇生日.TabIndex = 2;
            請選擇生日.Text = "請選擇生日";
            // 
            // 關於你
            // 
            關於你.AutoSize = true;
            關於你.Location = new Point(403, 56);
            關於你.Name = "關於你";
            關於你.Size = new Size(64, 23);
            關於你.TabIndex = 3;
            關於你.Text = "關於你";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(403, 132);
            label3.Name = "label3";
            label3.Size = new Size(118, 23);
            label3.TabIndex = 4;
            label3.Text = "你的星座是：";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(403, 177);
            label1.Name = "label1";
            label1.Size = new Size(154, 23);
            label1.TabIndex = 5;
            label1.Text = "你的生命靈數是：";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(關於你);
            Controls.Add(請選擇生日);
            Controls.Add(dateTimePicker1);
            Controls.Add(分析結果);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button 分析結果;
        private DateTimePicker dateTimePicker1;
        private Label 請選擇生日;
        private Label 關於你;
        private Label label3;
        private Label label1;
    }
}
