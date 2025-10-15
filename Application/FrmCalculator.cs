using System;
using System.Windows.Forms;

namespace CalculatorApplication
{
    public partial class FrmCalculator : Form
    {
        // Declare CalculatorClass variable (Step 8)
        private CalculatorClass cal;

        // Variables for inputs (Step 9)
        private double num1;
        private double num2;

        public FrmCalculator()
        {
            InitializeComponent();
            // Instantiate CalculatorClass (Step 8)
            cal = new CalculatorClass();
        }

        // Button click event handler (Step 10)
        private void btnEqual_Click(object sender, EventArgs e)
        {
            // Get values from textboxes (Step 11)
            num1 = Convert.ToDouble(txtBoxInput1.Text);
            num2 = Convert.ToDouble(txtBoxInput2.Text);

            // Validate selected operator and perform calculation (Step 13)
            if (cbOperator.SelectedItem.ToString() == "+")
            {
                cal.CalculateEvent += new Formula<double>(cal.GetSum);
                lblDisplayTotal.Text = cal.GetSum(num1, num2).ToString();
                cal.CalculateEvent -= new Formula<double>(cal.GetSum);
            }
            else if (cbOperator.SelectedItem.ToString() == "-")
            {
                cal.CalculateEvent += new Formula<double>(cal.GetDifference);
                lblDisplayTotal.Text = cal.GetDifference(num1, num2).ToString();
                cal.CalculateEvent -= new Formula<double>(cal.GetDifference);
            }
            else if (cbOperator.SelectedItem.ToString() == "*")
            {
                cal.CalculateEvent += new Formula<double>(cal.GetProduct);
                lblDisplayTotal.Text = cal.GetProduct(num1, num2).ToString();
                cal.CalculateEvent -= new Formula<double>(cal.GetProduct);
            }
            else if (cbOperator.SelectedItem.ToString() == "/")
            {
                cal.CalculateEvent += new Formula<double>(cal.GetQuotient);
                lblDisplayTotal.Text = cal.GetQuotient(num1, num2).ToString();
                cal.CalculateEvent -= new Formula<double>(cal.GetQuotient);
            }
        }
    }
}
