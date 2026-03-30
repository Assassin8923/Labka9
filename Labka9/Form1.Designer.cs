namespace Lab9_AreaCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            groupBoxFigure = new GroupBox();
            radioSquare = new RadioButton();
            checkBoxFromFile = new CheckBox();
            radioRectangle = new RadioButton();
            radioCircle = new RadioButton();
            labelParam1 = new Label();
            labelParam2 = new Label();
            labelResult = new Label();
            textBoxParam1 = new TextBox();
            textBoxParam2 = new TextBox();
            buttonCalculate = new Button();
            groupBoxFigure.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxFigure
            // 
            groupBoxFigure.BackColor = Color.Red;
            groupBoxFigure.Controls.Add(radioSquare);
            groupBoxFigure.Controls.Add(checkBoxFromFile);
            groupBoxFigure.Controls.Add(radioRectangle);
            groupBoxFigure.Controls.Add(radioCircle);
            groupBoxFigure.ForeColor = SystemColors.ActiveCaptionText;
            groupBoxFigure.Location = new Point(23, 20);
            groupBoxFigure.Margin = new Padding(3, 4, 3, 4);
            groupBoxFigure.Name = "groupBoxFigure";
            groupBoxFigure.Padding = new Padding(3, 4, 3, 4);
            groupBoxFigure.Size = new Size(398, 139);
            groupBoxFigure.TabIndex = 0;
            groupBoxFigure.TabStop = false;
            groupBoxFigure.Text = "Оберіть фігуру";
            // 
            // radioSquare
            // 
            radioSquare.AutoSize = true;
            radioSquare.Checked = true;
            radioSquare.Location = new Point(17, 40);
            radioSquare.Margin = new Padding(3, 4, 3, 4);
            radioSquare.Name = "radioSquare";
            radioSquare.Size = new Size(86, 24);
            radioSquare.TabIndex = 0;
            radioSquare.TabStop = true;
            radioSquare.Text = "Квадрат";
            radioSquare.CheckedChanged += RadioButton_CheckedChanged;
            // 
            // checkBoxFromFile
            // 
            checkBoxFromFile.AutoSize = true;
            checkBoxFromFile.Location = new Point(217, 40);
            checkBoxFromFile.Margin = new Padding(3, 4, 3, 4);
            checkBoxFromFile.Name = "checkBoxFromFile";
            checkBoxFromFile.Size = new Size(175, 24);
            checkBoxFromFile.TabIndex = 1;
            checkBoxFromFile.Text = "Зчитати дані з файлу";
            checkBoxFromFile.CheckedChanged += CheckBoxFromFile_CheckedChanged;
            // 
            // radioRectangle
            // 
            radioRectangle.AutoSize = true;
            radioRectangle.Location = new Point(17, 93);
            radioRectangle.Margin = new Padding(3, 4, 3, 4);
            radioRectangle.Name = "radioRectangle";
            radioRectangle.Size = new Size(123, 24);
            radioRectangle.TabIndex = 1;
            radioRectangle.Text = "Прямокутник";
            radioRectangle.CheckedChanged += RadioButton_CheckedChanged;
            // 
            // radioCircle
            // 
            radioCircle.AutoSize = true;
            radioCircle.Location = new Point(17, 65);
            radioCircle.Margin = new Padding(3, 4, 3, 4);
            radioCircle.Name = "radioCircle";
            radioCircle.Size = new Size(65, 24);
            radioCircle.TabIndex = 2;
            radioCircle.Text = "Коло";
            radioCircle.CheckedChanged += RadioButton_CheckedChanged;
            // 
            // labelParam1
            // 
            labelParam1.AutoSize = true;
            labelParam1.Location = new Point(441, 33);
            labelParam1.Name = "labelParam1";
            labelParam1.Size = new Size(93, 20);
            labelParam1.TabIndex = 2;
            labelParam1.Text = "Сторона (a):";
            // 
            // labelParam2
            // 
            labelParam2.AutoSize = true;
            labelParam2.Location = new Point(441, 88);
            labelParam2.Name = "labelParam2";
            labelParam2.Size = new Size(94, 20);
            labelParam2.TabIndex = 4;
            labelParam2.Text = "Сторона (b):";
            labelParam2.Visible = false;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 14F);
            labelResult.Location = new Point(23, 184);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(120, 32);
            labelResult.TabIndex = 8;
            labelResult.Text = "Результат";
            labelResult.Click += labelResult_Click;
            // 
            // textBoxParam1
            // 
            textBoxParam1.Location = new Point(441, 57);
            textBoxParam1.Margin = new Padding(3, 4, 3, 4);
            textBoxParam1.Name = "textBoxParam1";
            textBoxParam1.Size = new Size(205, 27);
            textBoxParam1.TabIndex = 3;
            // 
            // textBoxParam2
            // 
            textBoxParam2.Location = new Point(441, 112);
            textBoxParam2.Margin = new Padding(3, 4, 3, 4);
            textBoxParam2.Name = "textBoxParam2";
            textBoxParam2.Size = new Size(205, 27);
            textBoxParam2.TabIndex = 5;
            textBoxParam2.Visible = false;
            // 
            // buttonCalculate
            // 
            buttonCalculate.BackColor = Color.Red;
            buttonCalculate.FlatStyle = FlatStyle.Flat;
            buttonCalculate.ForeColor = SystemColors.ActiveCaptionText;
            buttonCalculate.Location = new Point(678, 74);
            buttonCalculate.Margin = new Padding(3, 4, 3, 4);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(183, 47);
            buttonCalculate.TabIndex = 6;
            buttonCalculate.Text = "Обчислити";
            buttonCalculate.UseVisualStyleBackColor = false;
            buttonCalculate.Click += ButtonCalculate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(873, 407);
            Controls.Add(groupBoxFigure);
            Controls.Add(labelParam1);
            Controls.Add(textBoxParam1);
            Controls.Add(labelParam2);
            Controls.Add(labelResult);
            Controls.Add(textBoxParam2);
            Controls.Add(buttonCalculate);
            ForeColor = Color.Red;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Лаб. 9";
            groupBoxFigure.ResumeLayout(false);
            groupBoxFigure.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxFigure;
        private System.Windows.Forms.RadioButton radioSquare;
        private System.Windows.Forms.RadioButton radioRectangle;
        private System.Windows.Forms.RadioButton radioCircle;
        private System.Windows.Forms.CheckBox checkBoxFromFile;
        private System.Windows.Forms.Label labelParam1;
        private System.Windows.Forms.Label labelParam2;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.TextBox textBoxParam1;
        private System.Windows.Forms.TextBox textBoxParam2;
        private System.Windows.Forms.Button buttonCalculate;
    }
}
