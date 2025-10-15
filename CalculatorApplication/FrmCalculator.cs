using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApplication
{
    public partial class FrmCalculator : Form
    {
        // Declare variable for CalculatorClass
        private CalculatorClass cal;
        
        // Variables for storing numbers
        private double num1;
        private double num2;

        public FrmCalculator()
        {
            InitializeComponent();
            // Instantiate CalculatorClass inside constructor
            cal = new CalculatorClass();
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Text = "Calculator Application";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterScreen;

            // TextBox for first input (txtBoxInput1)
            txtBoxInput1 = new TextBox();
            txtBoxInput1.Name = "txtBoxInput1";
            txtBoxInput1.Font = new Font("Microsoft Sans Serif", 12F);
            txtBoxInput1.Location = new Point(30, 30);
            txtBoxInput1.Size = new Size(100, 26);
            this.Controls.Add(txtBoxInput1);

            // ComboBox for operator (cbOperator)
            cbOperator = new ComboBox();
            cbOperator.Name = "cbOperator";
            cbOperator.Font = new Font("Consolas", 12F);
            cbOperator.Location = new Point(150, 30);
            cbOperator.Size = new Size(50, 26);
            cbOperator.DropDownStyle = ComboBoxStyle.DropDownList;
            
            // Add arithmetic operators
            cbOperator.Items.Add("+");
            cbOperator.Items.Add("-");
            cbOperator.Items.Add("*");
            cbOperator.Items.Add("/");
            
            this.Controls.Add(cbOperator);

            // TextBox for second input (txtBoxInput2)
            txtBoxInput2 = new TextBox();
            txtBoxInput2.Name = "txtBoxInput2";
            txtBoxInput2.Font = new Font("Microsoft Sans Serif", 12F);
            txtBoxInput2.Location = new Point(220, 30);
            txtBoxInput2.Size = new Size(100, 26);
            this.Controls.Add(txtBoxInput2);

            // Button for equals (btnEqual)
            btnEqual = new Button();
            btnEqual.Name = "btnEqual";
            btnEqual.Text = "=";
            btnEqual.Font = new Font("Consolas", 14F);
            btnEqual.Location = new Point(150, 80);
            btnEqual.Size = new Size(50, 30);
            btnEqual.Click += new EventHandler(btnEqual_Click);
            this.Controls.Add(btnEqual);

            // Label for displaying total (lblDisplayTotal)
            lblDisplayTotal = new Label();
            lblDisplayTotal.Name = "lblDisplayTotal";
            lblDisplayTotal.Text = "0";
            lblDisplayTotal.Font = new Font("Microsoft Sans Serif", 12F);
            lblDisplayTotal.Location = new Point(30, 130);
            lblDisplayTotal.Size = new Size(290, 26);
            lblDisplayTotal.BackColor = Color.LightGray;
            lblDisplayTotal.BorderStyle = BorderStyle.FixedSingle;
            lblDisplayTotal.TextAlign = ContentAlignment.MiddleRight;
            this.Controls.Add(lblDisplayTotal);
        }

        // Control declarations
        private TextBox txtBoxInput1;
        private ComboBox cbOperator;
        private TextBox txtBoxInput2;
        private Button btnEqual;
        private Label lblDisplayTotal;

        // Button click event handler
        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                // Get values from textboxes and convert to double
                num1 = Convert.ToDouble(txtBoxInput1.Text);
                num2 = Convert.ToDouble(txtBoxInput2.Text);

                // Validate that an operator is selected
                if (cbOperator.SelectedItem == null)
                {
                    MessageBox.Show("Please select an operator", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string selectedOperator = cbOperator.SelectedItem.ToString();

                // Switch statement to handle different operators
                switch (selectedOperator)
                {
                    case "+":
                        // Add delegate, calculate, display result, remove delegate
                        cal.CalculateEvent += new Formula<double>(cal.GetSum);
                        Console.WriteLine("Added the Delegate for Sum");
                        lblDisplayTotal.Text = cal.GetSum(num1, num2).ToString();
                        cal.CalculateEvent -= new Formula<double>(cal.GetSum);
                        Console.WriteLine("Removed the Delegate for Sum");
                        break;

                    case "-":
                        // Add delegate, calculate, display result, remove delegate
                        cal.CalculateEvent += new Formula<double>(cal.GetDifference);
                        Console.WriteLine("Added the Delegate for Difference");
                        lblDisplayTotal.Text = cal.GetDifference(num1, num2).ToString();
                        cal.CalculateEvent -= new Formula<double>(cal.GetDifference);
                        Console.WriteLine("Removed the Delegate for Difference");
                        break;

                    case "*":
                        // Add delegate, calculate, display result, remove delegate
                        cal.CalculateEvent += new Formula<double>(cal.GetProduct);
                        Console.WriteLine("Added the Delegate for Product");
                        lblDisplayTotal.Text = cal.GetProduct(num1, num2).ToString();
                        cal.CalculateEvent -= new Formula<double>(cal.GetProduct);
                        Console.WriteLine("Removed the Delegate for Product");
                        break;

                    case "/":
                        // Add delegate, calculate, display result, remove delegate
                        cal.CalculateEvent += new Formula<double>(cal.GetQuotient);
                        Console.WriteLine("Added the Delegate for Quotient");
                        lblDisplayTotal.Text = cal.GetQuotient(num1, num2).ToString();
                        cal.CalculateEvent -= new Formula<double>(cal.GetQuotient);
                        Console.WriteLine("Removed the Delegate for Quotient");
                        break;

                    default:
                        MessageBox.Show("Invalid operator selected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblDisplayTotal.Text = "Error";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
