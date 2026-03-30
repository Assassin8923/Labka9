using System;
using System.IO;
using System.Windows.Forms;

namespace Lab9_AreaCalculator
{
    public partial class Form1 : Form
    {

        private readonly string FilePath = "input_data.txt";
        private readonly string OutputFilePath = "output.txt";

        public Form1()
        {
            InitializeComponent();
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            if (radioSquare.Checked)
            {
                labelParam1.Text = "Сторона:";
                labelParam2.Visible = false;
                textBoxParam2.Visible = false;
            }
            else if (radioRectangle.Checked)
            {
                labelParam1.Text = "Довжина:";
                labelParam2.Text = "Висота:";
                bool show = !checkBoxFromFile.Checked;
                labelParam2.Visible = true;
                textBoxParam2.Visible = true;
            }
            else if (radioCircle.Checked)
            {
                labelParam1.Text = "Радіус (r):";
                labelParam2.Visible = false;
                textBoxParam2.Visible = false;
            }

            if (checkBoxFromFile.Checked)
            {
                labelParam1.Visible = false;
                textBoxParam1.Visible = false;
            }
            else
            {
                labelParam1.Visible = true;
                textBoxParam1.Visible = true;
            }
        }

        private void RadioButton_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateLabels();
        }

        private void CheckBoxFromFile_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateLabels();
        }

        private bool ReadDataFromFile(out double param1, out double param2)
        {
            param1 = 0;
            param2 = 0;

            if (File.Exists(FilePath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(FilePath);
                    if (lines.Length > 0)
                    {
                        double.TryParse(lines[0].Replace('.', ','), out param1);
                    }

                    if (lines.Length > 1)
                    {
                        double.TryParse(lines[1].Replace('.', ','), out param2);
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка зчитування файлу: " + ex.Message);
                    return false;
                }
            }
        }

                

        private bool ReadDataFromTextBoxes(out double param1, out double param2)
        {
            param1 = 0;
            param2 = 0;

            if (!double.TryParse(textBoxParam1.Text.Replace('.', ','), out param1))
            {
                MessageBox.Show("Введіть коректне числове значення для першого параметра!",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (radioRectangle.Checked)
            {
                if (!double.TryParse(textBoxParam2.Text.Replace('.', ','), out param2))
                {
                    MessageBox.Show("Введіть коректне числове значення для другого параметра!",
                        "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private double CalculateArea(string figureType, double param1, double param2)
        {
            switch (figureType)
            {
                case "Квадрат":
                    return param1 * param1;

                case "Прямокутник":
                    return param1 * param2;

                case "Коло":
                    return Math.PI * param1 * param1;

                default:
                    return 0;
            }
        }

        private string GetSelectedFigure()
        {
            if (radioSquare.Checked) return "Квадрат";
            if (radioRectangle.Checked) return "Прямокутник";
            if (radioCircle.Checked) return "Коло";
            return "Невідома";
        }

        private string GetFormula(string figureType, double param1, double param2, double area)
        {
            switch (figureType)
            {
                case "Квадрат":
                    return $"S = a * a = {param1} * {param1} = {area:F1}";

                case "Прямокутник":
                    return $"S = a * b = {param1} * {param2} = {area:F1}";

                case "Коло":
                    return $"S = π * r² = π * {param1}² = {area:F1}";

                default:
                    return "";
            }
        }

        private void WriteResultToFile(string figureType, double param1, double param2, double area)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                string line = $"[{timestamp}] Фігура: {figureType} | ";

                switch (figureType)
                {
                    case "Квадрат":
                        line += $"a = {param1} | ";
                        break;
                    case "Прямокутник":
                        line += $"a = {param1}, b = {param2} | ";
                        break;
                    case "Коло":
                        line += $"r = {param1} | ";
                        break;
                }

                line += $"Площа = {area:F1}";

                File.AppendAllText(OutputFilePath, line + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка запису у файл: {ex.Message}",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCalculate_Click(object? sender, EventArgs e)
        {
            double param1, param2;

            if (checkBoxFromFile.Checked)
            {
                if (!ReadDataFromFile(out param1, out param2))
                    return;
            }
            else
            {
                if (!ReadDataFromTextBoxes(out param1, out param2))
                    return;
            }

            if (param1 <= 0)
            {
                MessageBox.Show("Значення першого параметра має бути додатнім!",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (radioRectangle.Checked && param2 <= 0)
            {
                MessageBox.Show("Значення другого параметра має бути додатнім!",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string figureType = GetSelectedFigure();
            double area = CalculateArea(figureType, param1, param2);
            string formula = GetFormula(figureType, param1, param2, area);

            labelResult.Text = $"Фігура: {figureType}\r\n{formula}";

            WriteResultToFile(figureType, param1, param2, area);
        }


        private void ButtonClear_Click(object? sender, EventArgs e)
        {
            textBoxParam1.Clear();
            textBoxParam2.Clear();
        }

        private void labelResult_Click(object sender, EventArgs e)
        {

        }
    }
}
