using System;
using System.Drawing;
using System.Windows.Forms;

namespace cal
{
    public partial class Form1 : Form
    {
        // Color scheme
        private readonly Color DarkBackground = Color.FromArgb(40, 44, 52);
        private readonly Color DarkerBackground = Color.FromArgb(28, 32, 40);
        private readonly Color DisplayBackground = Color.FromArgb(20, 24, 30);
        private readonly Color NumberButtonColor = Color.FromArgb(60, 64, 72);
        private readonly Color OperationButtonColor = Color.FromArgb(0, 122, 204); // Blue
        private readonly Color FunctionButtonColor = Color.FromArgb(86, 156, 214); // Light Blue
        private readonly Color ClearButtonColor = Color.FromArgb(215, 95, 95); // Red
        private readonly Color MemoryButtonColor = Color.FromArgb(155, 89, 182); // Purple

        private double currentValue = 0;
        private double memoryValue = 0;
        private string currentOperation = "";
        private bool startNewNumber = true;
        private bool memoryActive = false;

        public Form1()
        {
            InitializeComponent();
            InitializeModernUI();
            StyleAllButtons();
        }

        private void InitializeModernUI()
        {
            this.BackColor = DarkBackground;
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.Text = "Calculator";

            txtDisplay1.BackColor = DisplayBackground;
            txtDisplay1.ForeColor = Color.White;
            txtDisplay1.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            txtDisplay1.TextAlign = HorizontalAlignment.Right;
            txtDisplay1.BorderStyle = BorderStyle.None;
            txtDisplay1.Multiline = true;
            txtDisplay1.Height = 60;

            lblExpression.BackColor = DisplayBackground;
            lblExpression.ForeColor = Color.FromArgb(150, 150, 150);
            lblExpression.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lblExpression.TextAlign = ContentAlignment.MiddleRight;

            lblMemory.ForeColor = FunctionButtonColor;
            lblMemory.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            if (statusLabel != null)
            {
                statusLabel.ForeColor = Color.OrangeRed;
                statusLabel.Font = new Font("Segoe UI", 9);
            }

            if (lblMemoryStatus != null)
            {
                lblMemoryStatus.ForeColor = Color.LightBlue;
                lblMemoryStatus.Font = new Font("Segoe UI", 9);
            }

            
        }

        private void StyleAllButtons()
        {
            StyleButton(btn0, NumberButtonColor, Color.White);
            StyleButton(btn1, NumberButtonColor, Color.White);
            StyleButton(btn2, NumberButtonColor, Color.White);
            StyleButton(btn3, NumberButtonColor, Color.White);
            StyleButton(btn4, NumberButtonColor, Color.White);
            StyleButton(btn5, NumberButtonColor, Color.White);
            StyleButton(btn6, NumberButtonColor, Color.White); 
            StyleButton(btn7, NumberButtonColor, Color.White);
            StyleButton(btn8, NumberButtonColor, Color.White); 
            StyleButton(btn9, NumberButtonColor, Color.White);

            // Operation buttons
            StyleButton(btnplus, OperationButtonColor, Color.White, true);
            StyleButton(btnnegative, OperationButtonColor, Color.White, true);
            StyleButton(btnx, OperationButtonColor, Color.White, true);
            StyleButton(btndivide, OperationButtonColor, Color.White, true);
            StyleButton(btnequl, OperationButtonColor, Color.White, true);

            // Clear buttons
            StyleButton(btnc, ClearButtonColor, Color.White, true);
            StyleButton(btnce, ClearButtonColor, Color.White, true);

            // Function buttons
            StyleButton(btnpecent, FunctionButtonColor, Color.White);
            StyleButton(btnxkarey2, FunctionButtonColor, Color.White);
            StyleButton(btnxkare1, FunctionButtonColor, Color.White);
            StyleButton(btnoneonx, FunctionButtonColor, Color.White);
            StyleButton(btnpositivenegative, FunctionButtonColor, Color.White);

            // Memory buttons
            StyleButton(btnmc, MemoryButtonColor, Color.White);
            StyleButton(btnmr, MemoryButtonColor, Color.White);
            StyleButton(btnmplus, MemoryButtonColor, Color.White);
            StyleButton(btnm, MemoryButtonColor, Color.White);

            StyleButton(btndot, NumberButtonColor, Color.White);
            StyleButton(btnthoy, FunctionButtonColor, Color.White);
        }

        private void StyleButton(Button btn, Color backColor, Color foreColor, bool isOperation = false)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            int hoverAdjustment = 20;
            Color hoverColor = Color.FromArgb(
                Math.Min(255, backColor.R + hoverAdjustment),
                Math.Min(255, backColor.G + hoverAdjustment),
                Math.Min(255, backColor.B + hoverAdjustment)
            );

            Color pressColor = Color.FromArgb(
                Math.Max(0, backColor.R - hoverAdjustment),
                Math.Max(0, backColor.G - hoverAdjustment),
                Math.Max(0, backColor.B - hoverAdjustment)
            );

            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.FlatAppearance.MouseDownBackColor = pressColor;

            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Font = isOperation ? new Font("Segoe UI", 12, FontStyle.Bold) : new Font("Segoe UI", 11, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;

            btn.Paint += (sender, e) =>
            {
                Button button = (Button)sender;
                ControlPaint.DrawBorder(e.Graphics, button.ClientRectangle,
                    Color.Transparent, 0, ButtonBorderStyle.None, 
                    Color.Transparent, 0, ButtonBorderStyle.None, 
                    Color.FromArgb(30, 0, 0, 0), 1, ButtonBorderStyle.Solid, 
                    Color.FromArgb(30, 0, 0, 0), 1, ButtonBorderStyle.Solid); 
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtDisplay1.Text = "0";
            txtDisplay1.ReadOnly = true;
            lblExpression.Text = "";

            UpdateMemoryStatus();
        }


        private void btn0_Click_1(object sender, EventArgs e) => AppendNumber("0");
        private void btn1_Click(object sender, EventArgs e) => AppendNumber("1");
        private void btn2_Click(object sender, EventArgs e) => AppendNumber("2");
        private void btn3_Click(object sender, EventArgs e) => AppendNumber("3");
        private void btn4_Click(object sender, EventArgs e) => AppendNumber("4");
        private void btn5_Click(object sender, EventArgs e) => AppendNumber("5");
        private void button4_Click(object sender, EventArgs e) => AppendNumber("6"); // btn6
        private void btn7_Click(object sender, EventArgs e) => AppendNumber("7");
        private void button1_Click(object sender, EventArgs e) => AppendNumber("8"); // btn8
        private void btn9_Click(object sender, EventArgs e) => AppendNumber("9");

        private void AppendNumber(string number)
        {
            if (startNewNumber || txtDisplay1.Text == "0")
            {
                txtDisplay1.Text = number;
                startNewNumber = false;
            }
            else
            {
                if (txtDisplay1.Text.Length < 16)
                {
                    txtDisplay1.Text += number;
                }
            }
        }

        private void btndot_Click_1(object sender, EventArgs e)
        {
            if (startNewNumber)
            {
                txtDisplay1.Text = "0.";
                startNewNumber = false;
            }
            else if (!txtDisplay1.Text.Contains("."))
            {
                txtDisplay1.Text += ".";
            }
        }

        private void btnplus_Click(object sender, EventArgs e)
        {
            PerformOperation();
            currentOperation = "+";
            UpdateExpressionLabel();
        }

        private void btnnegative_Click(object sender, EventArgs e)
        {
            PerformOperation();
            currentOperation = "-";
            UpdateExpressionLabel();
        }

        private void btnx_Click(object sender, EventArgs e)
        {
            PerformOperation();
            currentOperation = "×";
            UpdateExpressionLabel();
        }

        private void btndivide_Click(object sender, EventArgs e)
        {
            PerformOperation();
            currentOperation = "÷";
            UpdateExpressionLabel();
        }

        private void PerformOperation()
        {
            if (currentOperation != "" && !startNewNumber)
            {
                Calculate();
            }

            try
            {
                currentValue = double.Parse(txtDisplay1.Text);
            }
            catch
            {
                currentValue = 0;
            }

            startNewNumber = true;
        }

        private void UpdateExpressionLabel()
        {
            if (currentOperation != "")
            {
                lblExpression.Text = $"{FormatNumber(currentValue)} {currentOperation}";
            }
            else
            {
                lblExpression.Text = "";
            }
        }

        private void btnequl_Click_1(object sender, EventArgs e)
        {
            if (currentOperation != "" && !startNewNumber)
            {
                Calculate();
                currentOperation = "";
                lblExpression.Text = "";
            }
        }

        private void Calculate()
        {
            try
            {
                double secondValue = double.Parse(txtDisplay1.Text);
                double result = 0;
                bool isError = false;

                switch (currentOperation)
                {
                    case "+":
                        result = currentValue + secondValue;
                        break;
                    case "-":
                        result = currentValue - secondValue;
                        break;
                    case "×":
                        result = currentValue * secondValue;
                        break;
                    case "÷":
                        if (secondValue != 0)
                            result = currentValue / secondValue;
                        else
                        {
                            ShowError("Cannot divide by zero");
                            isError = true;
                        }
                        break;
                    default:
                        return;
                }

                if (!isError)
                {
                    txtDisplay1.Text = FormatNumber(result);
                    currentValue = result;
                    startNewNumber = true;

                }
            }
            catch (Exception ex)
            {
                ShowError($"Calculation error: {ex.Message}");
            }
        }

        private string FormatNumber(double number)
        {
            if (double.IsInfinity(number) || double.IsNaN(number))
                return "Error";

            if (Math.Abs(number) > 1e15 || (Math.Abs(number) < 1e-15 && number != 0))
                return number.ToString("G6");

            if (number == Math.Floor(number) && Math.Abs(number) < 1e10)
                return number.ToString("0");

            string formatted = number.ToString("G10");

            if (formatted.Contains("."))
            {
                formatted = formatted.TrimEnd('0').TrimEnd('.');
            }

            return formatted.Length == 0 ? "0" : formatted;
        }

        private void ShowError(string message)
        {
            txtDisplay1.Text = "Error";
            currentValue = 0;
            startNewNumber = true;
            lblExpression.Text = "";

            if (statusLabel != null)
            {
                statusLabel.Text = message;
                if (timerError != null)
                {
                    timerError.Enabled = true;
                }
            }
        }

        private void timerError_Tick(object sender, EventArgs e)
        {
            if (statusLabel != null)
            {
                statusLabel.Text = "";
            }
            if (timerError != null)
            {
                timerError.Enabled = false;
            }
        }

        

        private void btnc_Click(object sender, EventArgs e) => ClearAll();
        private void btnce_Click(object sender, EventArgs e) => ClearEntry();

        private void ClearAll()
        {
            txtDisplay1.Text = "0";
            currentValue = 0;
            currentOperation = "";
            startNewNumber = true;
            lblExpression.Text = "";
        }

        private void ClearEntry()
        {
            txtDisplay1.Text = "0";
            startNewNumber = true;
        }

        private void btnthoy_Click(object sender, EventArgs e)
        {
            if (txtDisplay1.Text.Length > 1 && txtDisplay1.Text != "0" && txtDisplay1.Text != "Error")
            {
                txtDisplay1.Text = txtDisplay1.Text.Substring(0, txtDisplay1.Text.Length - 1);
                if (txtDisplay1.Text == "" || txtDisplay1.Text == "-")
                {
                    txtDisplay1.Text = "0";
                }
            }
            else
            {
                txtDisplay1.Text = "0";
            }
        }

        // Scientific buttons
        private void btnpecent_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(txtDisplay1.Text);
                double result;

                if (currentOperation != "" && currentValue != 0)
                {
                    result = currentValue * val / 100;
                }
                else
                {
                    result = val / 100;
                }

                txtDisplay1.Text = FormatNumber(result);
                startNewNumber = true;
            }
            catch
            {
                ShowError("Invalid input for percentage");
            }
        }

        private void btnxkarey2_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(txtDisplay1.Text);
                double result = val * val;
                txtDisplay1.Text = FormatNumber(result);
                startNewNumber = true;
                lblExpression.Text = $"sqr({FormatNumber(val)})";
            }
            catch
            {
                ShowError("Invalid input for square");
            }
        }

        private void btnxkare1_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(txtDisplay1.Text);
                if (val >= 0)
                {
                    double result = Math.Sqrt(val);
                    txtDisplay1.Text = FormatNumber(result);
                    startNewNumber = true;
                    lblExpression.Text = $"√({FormatNumber(val)})";
                }
                else
                {
                    ShowError("Cannot calculate square root of negative number");
                }
            }
            catch
            {
                ShowError("Invalid input for square root");
            }
        }

        private void btnoneonx_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(txtDisplay1.Text);
                if (val != 0)
                {
                    double result = 1 / val;
                    txtDisplay1.Text = FormatNumber(result);
                    startNewNumber = true;
                    lblExpression.Text = $"1/({FormatNumber(val)})";
                }
                else
                {
                    ShowError("Cannot divide by zero");
                }
            }
            catch
            {
                ShowError("Invalid input for reciprocal");
            }
        }

        private void btnpositivenegative_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDisplay1.Text == "Error")
                {
                    ClearAll();
                    return;
                }

                double val = double.Parse(txtDisplay1.Text);
                txtDisplay1.Text = FormatNumber(-val);
            }
            catch
            {
                ShowError("Invalid input for sign change");
            }
        }

        // Memory functions
        private void btnmc_Click(object sender, EventArgs e)
        {
            memoryValue = 0;
            memoryActive = false;
            lblMemory.Text = "";
            UpdateMemoryStatus();
        }

        private void btnmr_Click(object sender, EventArgs e)
        {
            txtDisplay1.Text = FormatNumber(memoryValue);
            startNewNumber = true;
        }

        private void btnmplus_Click(object sender, EventArgs e)
        {
            try
            {
                memoryValue += double.Parse(txtDisplay1.Text);
                memoryActive = true;
                lblMemory.Text = "M";
                UpdateMemoryStatus();
                startNewNumber = true;
            }
            catch
            {
                ShowError("Invalid value for memory operation");
            }
        }

        private void btnm_Click(object sender, EventArgs e)
        {
            try
            {
                memoryValue -= double.Parse(txtDisplay1.Text);
                memoryActive = true;
                lblMemory.Text = "M";
                UpdateMemoryStatus();
                startNewNumber = true;
            }
            catch
            {
                ShowError("Invalid value for memory operation");
            }
        }

        private void UpdateMemoryStatus()
        {
            if (lblMemoryStatus != null)
            {
                lblMemoryStatus.Text = memoryActive ? $"Memory: {FormatNumber(memoryValue)}" : "Memory: Empty";
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.D0:
                case Keys.NumPad0:
                    AppendNumber("0");
                    return true;
                case Keys.D1:
                case Keys.NumPad1:
                    AppendNumber("1");
                    return true;
                case Keys.D2:
                case Keys.NumPad2:
                    AppendNumber("2");
                    return true;
                case Keys.D3:
                case Keys.NumPad3:
                    AppendNumber("3");
                    return true;
                case Keys.D4:
                case Keys.NumPad4:
                    AppendNumber("4");
                    return true;
                case Keys.D5:
                case Keys.NumPad5:
                    AppendNumber("5");
                    return true;
                case Keys.D6:
                case Keys.NumPad6:
                    AppendNumber("6");
                    return true;
                case Keys.D7:
                case Keys.NumPad7:
                    AppendNumber("7");
                    return true;
                case Keys.D8:
                case Keys.NumPad8:
                    AppendNumber("8");
                    return true;
                case Keys.D9:
                case Keys.NumPad9:
                    AppendNumber("9");
                    return true;
                case Keys.Add:
                    btnplus_Click(null, null);
                    return true;
                case Keys.Subtract:
                    btnnegative_Click(null, null);
                    return true;
                case Keys.Multiply:
                    btnx_Click(null, null);
                    return true;
                case Keys.Divide:
                    btndivide_Click(null, null);
                    return true;
                case Keys.Enter:
                    btnequl_Click_1(null, null);
                    return true;
                case Keys.Decimal:
                case Keys.OemPeriod:
                    btndot_Click_1(null, null);
                    return true;
                case Keys.Back:
                    btnthoy_Click(null, null);
                    return true;
                case Keys.Escape:
                    btnc_Click(null, null);
                    return true;
                case Keys.Delete:
                    btnce_Click(null, null);
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void txtDisplay1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}