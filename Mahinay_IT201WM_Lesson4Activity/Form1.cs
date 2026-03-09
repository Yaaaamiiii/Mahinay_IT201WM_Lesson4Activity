using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mahinay_IT201WM_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void basicPay_ratePerHour_TextChanged(object sender, EventArgs e)
        {
            // Validate that the input is numeric
            var txt = sender as TextBox;
            if (txt == null) return;

            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                double tmp;
                if (!double.TryParse(txt.Text, out tmp))
                {
                    MessageBox.Show("Please enter numbers only for Basic Pay Rate per Hour.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt.Clear();
                    txt.Focus();
                }
            }
        }

        private void otherIncome_ratePerHour_TextChanged(object sender, EventArgs e)
        {
            var txt = sender as TextBox;
            if (txt == null) return;

            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                double tmp;
                if (!double.TryParse(txt.Text, out tmp))
                {
                    MessageBox.Show("Please enter numbers only for Other Income Rate per Hour.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt.Clear();
                    txt.Focus();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Check required fields before calculation
            var required = new List<Tuple<TextBox, string>>()
            {
                Tuple.Create(this.employeeNumber, "Employee Number"),
                Tuple.Create(this.firstName, "First Name"),
                Tuple.Create(this.surname, "Surname"),
                Tuple.Create(this.basicPay_ratePerHour, "Basic Pay Rate/Hour"),
                Tuple.Create(this.basicPay_noOfHoursCutOff, "Basic Pay No. of Hours/Cut Off")
            };

            var missing = required.Where(r => string.IsNullOrWhiteSpace(r.Item1.Text)).Select(r => r.Item2).ToList();
            if (missing.Any())
            {
                var msg = "Please fill in the required fields before calculating:\n" + string.Join("\n", missing);
                MessageBox.Show(msg, "Missing Required Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                // Set focus to the first missing field
                var firstMissing = required.FirstOrDefault(r => string.IsNullOrWhiteSpace(r.Item1.Text));
                if (firstMissing != null) firstMissing.Item1.Focus();
                return;
            }

            // If validation passes, proceed with calculation (existing logic would go here)
            MessageBox.Show("All required fields are filled. Proceeding with calculation...", "Validation Passed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
