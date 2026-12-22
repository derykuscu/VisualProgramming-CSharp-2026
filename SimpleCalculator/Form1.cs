using System;
using System.Globalization;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += (s, e) => Calculate('+');
            btnSub.Click += (s, e) => Calculate('-');
            btnMul.Click += (s, e) => Calculate('*');
            btnDiv.Click += (s, e) => Calculate('/');
        }

        private void Calculate(char op)
        {
            if (!TryReadInputs(out double num1, out double num2))
                return;

            double result;

            switch (op)
            {
                case '+':
                    result = num1 + num2;
                    break;
                case '-':
                    result = num1 - num2;
                    break;
                case '*':
                    result = num1 * num2;
                    break;
                case '/':
                    if (num2 == 0)
                    {
                        MessageBox.Show("Cannot divide by zero.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        lblResult.Text = string.Empty;
                        return;
                    }
                    result = num1 / num2;
                    break;
                default:
                    return;
            }

            lblResult.Text = result.ToString("0.##", CultureInfo.CurrentCulture);
        }

        private bool TryReadInputs(out double num1, out double num2)
        {
            num1 = 0;
            num2 = 0;

            string s1 = txtFirst.Text.Trim();
            string s2 = txtSecond.Text.Trim();

            if (string.IsNullOrWhiteSpace(s1) || string.IsNullOrWhiteSpace(s2))
            {
                MessageBox.Show("Please enter both numbers.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            bool ok1 = double.TryParse(s1.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out num1);
            bool ok2 = double.TryParse(s2.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out num2);

            if (!ok1 || !ok2)
            {
                MessageBox.Show("Please enter valid numeric values.", "Parsing Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
    }
}