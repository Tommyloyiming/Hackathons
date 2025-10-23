namespace GuessTheNumber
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
            listBox1 = new ListBox();
            textBox1 = new TextBox();
            輸入label = new Label();
            遊戲歷程label = new Label();
            檢查答案 = new Button();
            放棄重來 = new Button();
            開始遊戲 = new Button();
            看答案 = new Button();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(418, 69);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(222, 280);
            listBox1.TabIndex = 0;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(32, 268);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 30);
            textBox1.TabIndex = 1;
            // 
            // 輸入label
            // 
            輸入label.AutoSize = true;
            輸入label.Location = new Point(32, 232);
            輸入label.Name = "輸入label";
            輸入label.Size = new Size(46, 23);
            輸入label.TabIndex = 2;
            輸入label.Text = "輸入";
            // 
            // 遊戲歷程label
            // 
            遊戲歷程label.AutoSize = true;
            遊戲歷程label.Location = new Point(418, 35);
            遊戲歷程label.Name = "遊戲歷程label";
            遊戲歷程label.Size = new Size(82, 23);
            遊戲歷程label.TabIndex = 3;
            遊戲歷程label.Text = "遊戲歷程";
            // 
            // 檢查答案
            // 
            檢查答案.Location = new Point(32, 379);
            檢查答案.Name = "檢查答案";
            檢查答案.Size = new Size(132, 43);
            檢查答案.TabIndex = 4;
            檢查答案.Text = "檢查答案";
            檢查答案.UseVisualStyleBackColor = true;
            檢查答案.Click += 檢查答案_Click;
            // 
            // 放棄重來
            // 
            放棄重來.Location = new Point(185, 379);
            放棄重來.Name = "放棄重來";
            放棄重來.Size = new Size(132, 43);
            放棄重來.TabIndex = 5;
            放棄重來.Text = "放棄重來";
            放棄重來.UseVisualStyleBackColor = true;
            放棄重來.Click += 放棄重來_Click;
            // 
            // 開始遊戲
            // 
            開始遊戲.Location = new Point(32, 35);
            開始遊戲.Name = "開始遊戲";
            開始遊戲.Size = new Size(132, 43);
            開始遊戲.TabIndex = 6;
            開始遊戲.Text = "開始遊戲";
            開始遊戲.UseVisualStyleBackColor = true;
            開始遊戲.Click += 開始遊戲_Click;
            // 
            // 看答案
            // 
            看答案.Location = new Point(32, 115);
            看答案.Name = "看答案";
            看答案.Size = new Size(132, 43);
            看答案.TabIndex = 7;
            看答案.Text = "看答案";
            看答案.UseVisualStyleBackColor = true;
            看答案.Click += 看答案_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(看答案);
            Controls.Add(開始遊戲);
            Controls.Add(放棄重來);
            Controls.Add(檢查答案);
            Controls.Add(遊戲歷程label);
            Controls.Add(輸入label);
            Controls.Add(textBox1);
            Controls.Add(listBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private TextBox textBox1;
        private Label 輸入label;
        private Label 遊戲歷程label;
        private Button 檢查答案;
        private Button 放棄重來;
        private Button 開始遊戲;
        private Button 看答案;
    }
}
