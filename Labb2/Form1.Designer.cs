namespace Labb2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

       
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
            label2 = new Label();
            label3 = new Label();
            txtID = new TextBox();
            txtMax = new TextBox();
            txtMin = new TextBox();
            label4 = new Label();
            btnInit = new Button();
            txt10 = new TextBox();
            txt20 = new TextBox();
            txt50 = new TextBox();
            txt100 = new TextBox();
            txt200 = new TextBox();
            textBox9 = new TextBox();
            textBox10 = new TextBox();
            button2 = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            btnLoad = new Button();
            txt1000 = new TextBox();
            txt500 = new TextBox();
            label14 = new Label();
            label13 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            txtInfo = new TextBox();
            btnShow = new Button();
            btnWithdraw = new Button();
            labelWithdraw = new Label();
            txtWithdraw = new TextBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(109, 71);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 0;
            label1.Text = "ATM ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(109, 142);
            label2.Name = "label2";
            label2.Size = new Size(34, 20);
            label2.TabIndex = 1;
            label2.Text = "Min";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(109, 214);
            label3.Name = "label3";
            label3.Size = new Size(37, 20);
            label3.TabIndex = 2;
            label3.Text = "Max";
            // 
            // txtID
            // 
            txtID.Location = new Point(192, 71);
            txtID.Name = "txtID";
            txtID.Size = new Size(115, 27);
            txtID.TabIndex = 3;
            txtID.TextChanged += txtID_TextChanged;
            // 
            // txtMax
            // 
            txtMax.Location = new Point(192, 214);
            txtMax.Name = "txtMax";
            txtMax.Size = new Size(115, 27);
            txtMax.TabIndex = 4;
            // 
            // txtMin
            // 
            txtMin.Location = new Point(192, 139);
            txtMin.Name = "txtMin";
            txtMin.Size = new Size(115, 27);
            txtMin.TabIndex = 5;
            txtMin.TextChanged += textBox3_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(99, 287);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 6;
            // 
            // btnInit
            // 
            btnInit.Location = new Point(150, 287);
            btnInit.Name = "btnInit";
            btnInit.Size = new Size(157, 61);
            btnInit.TabIndex = 7;
            btnInit.Text = "Ініціалізувати";
            btnInit.UseVisualStyleBackColor = true;
            btnInit.Click += btnInit_Click;
            // 
            // txt10
            // 
            txt10.Location = new Point(188, 34);
            txt10.Name = "txt10";
            txt10.Size = new Size(115, 27);
            txt10.TabIndex = 9;
            // 
            // txt20
            // 
            txt20.Location = new Point(376, 37);
            txt20.Name = "txt20";
            txt20.Size = new Size(115, 27);
            txt20.TabIndex = 10;
            // 
            // txt50
            // 
            txt50.Location = new Point(188, 102);
            txt50.Name = "txt50";
            txt50.Size = new Size(115, 27);
            txt50.TabIndex = 11;
            // 
            // txt100
            // 
            txt100.Location = new Point(376, 105);
            txt100.Name = "txt100";
            txt100.Size = new Size(115, 27);
            txt100.TabIndex = 12;
            // 
            // txt200
            // 
            txt200.Location = new Point(188, 167);
            txt200.Name = "txt200";
            txt200.Size = new Size(115, 27);
            txt200.TabIndex = 13;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(-273, 247);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(115, 27);
            textBox9.TabIndex = 14;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(255, 382);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(115, 27);
            textBox10.TabIndex = 15;
            // 
            // button2
            // 
            button2.Location = new Point(255, 483);
            button2.Name = "button2";
            button2.Size = new Size(90, 36);
            button2.TabIndex = 16;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(835, 415);
            tabControl1.TabIndex = 17;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(txtID);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(txtMin);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(txtMax);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(btnInit);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(827, 382);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Ініціалізація банкомата";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnLoad);
            tabPage2.Controls.Add(txt1000);
            tabPage2.Controls.Add(txt500);
            tabPage2.Controls.Add(label14);
            tabPage2.Controls.Add(label13);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(txt10);
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(txt20);
            tabPage2.Controls.Add(textBox10);
            tabPage2.Controls.Add(txt50);
            tabPage2.Controls.Add(textBox9);
            tabPage2.Controls.Add(txt100);
            tabPage2.Controls.Add(txt200);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(827, 382);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Завантаження купюр";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(334, 240);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(157, 61);
            btnLoad.TabIndex = 28;
            btnLoad.Text = "Завантажити купюри";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // txt1000
            // 
            txt1000.Location = new Point(188, 228);
            txt1000.Name = "txt1000";
            txt1000.Size = new Size(115, 27);
            txt1000.TabIndex = 27;
            // 
            // txt500
            // 
            txt500.Location = new Point(376, 170);
            txt500.Name = "txt500";
            txt500.Size = new Size(115, 27);
            txt500.TabIndex = 26;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(337, 170);
            label14.Name = "label14";
            label14.Size = new Size(33, 20);
            label14.TabIndex = 25;
            label14.Text = "500";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(141, 228);
            label13.Name = "label13";
            label13.Size = new Size(41, 20);
            label13.TabIndex = 24;
            label13.Text = "1000";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(255, 441);
            label11.Name = "label11";
            label11.Size = new Size(58, 20);
            label11.TabIndex = 23;
            label11.Text = "label11";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(157, 382);
            label10.Name = "label10";
            label10.Size = new Size(58, 20);
            label10.TabIndex = 22;
            label10.Text = "label10";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(149, 167);
            label9.Name = "label9";
            label9.Size = new Size(33, 20);
            label9.TabIndex = 21;
            label9.Text = "200";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(337, 105);
            label8.Name = "label8";
            label8.Size = new Size(33, 20);
            label8.TabIndex = 20;
            label8.Text = "100";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(157, 105);
            label7.Name = "label7";
            label7.Size = new Size(25, 20);
            label7.TabIndex = 19;
            label7.Text = "50";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(345, 37);
            label6.Name = "label6";
            label6.Size = new Size(25, 20);
            label6.TabIndex = 18;
            label6.Text = "20";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(157, 37);
            label5.Name = "label5";
            label5.Size = new Size(25, 20);
            label5.TabIndex = 17;
            label5.Text = "10";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(txtWithdraw);
            tabPage3.Controls.Add(labelWithdraw);
            tabPage3.Controls.Add(btnWithdraw);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(827, 382);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Зняття грошей";
            tabPage3.UseVisualStyleBackColor = true;
            tabPage3.Click += tabPage3_Click;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(txtInfo);
            tabPage4.Controls.Add(btnShow);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(827, 382);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Інформація";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // txtInfo
            // 
            txtInfo.AllowDrop = true;
            txtInfo.Location = new Point(15, 115);
            txtInfo.Multiline = true;
            txtInfo.Name = "txtInfo";
            txtInfo.Size = new Size(796, 264);
            txtInfo.TabIndex = 22;
            txtInfo.Click += btnShow_Click;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(303, 51);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(216, 58);
            btnShow.TabIndex = 21;
            btnShow.Text = "Показати стан";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // btnWithdraw
            // 
            btnWithdraw.Location = new Point(338, 210);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(130, 49);
            btnWithdraw.TabIndex = 0;
            btnWithdraw.Text = "Зняти";
            btnWithdraw.UseVisualStyleBackColor = true;
            btnWithdraw.Click += btnWithdraw_Click_1;
            // 
            // labelWithdraw
            // 
            labelWithdraw.AutoSize = true;
            labelWithdraw.Location = new Point(276, 119);
            labelWithdraw.Name = "labelWithdraw";
            labelWithdraw.Size = new Size(44, 20);
            labelWithdraw.TabIndex = 1;
            labelWithdraw.Text = "Сума";
            // 
            // txtWithdraw
            // 
            txtWithdraw.Location = new Point(353, 119);
            txtWithdraw.Name = "txtWithdraw";
            txtWithdraw.Size = new Size(115, 27);
            txtWithdraw.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(846, 432);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtID;
        private TextBox txtMax;
        private TextBox txtMin;
        private Label label4;
        private Button btnInit;
        private TextBox txt10;
        private TextBox txt20;
        private TextBox txt50;
        private TextBox txt100;
        private TextBox txt200;
        private TextBox textBox9;
        private TextBox textBox10;
        private Button button2;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Button btnShow;
        private TextBox txtInfo;
        private Button btnLoad;
        private TextBox txt1000;
        private TextBox txt500;
        private Label label14;
        private Label label13;
        private Label labelWithdraw;
        private TextBox txtWithdraw;
        private Button btnWithdraw;
    }
}
