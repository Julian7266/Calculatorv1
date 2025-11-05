using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double firstNum, secondNum, answer;

            firstNum = Convert.ToDouble(txtFirst.Text);
             secondNum = Convert.ToDouble(txtSecond.Text);

            try
            {
                if (rbAddition.Checked == true)
                {
                    answer = firstNum + secondNum;
                    lblDisplay.Text = Convert.ToString(answer);
                }
                else if (rbSubtraction.Checked == true)
                {
                    answer = firstNum - secondNum;
                    lblDisplay.Text = Convert.ToString(answer);

                }
                else if (rbDivision.Checked == true)
                {
                    answer = firstNum / secondNum;
                    lblDisplay.Text = Convert.ToString(answer);

                }
                else if (rbMultiplication.Checked == true)
                {
                    answer = firstNum * secondNum;
                    lblDisplay.Text = Convert.ToString(answer);

                }
                else if (rbModulus.Checked == true)
                {
                    answer = firstNum % secondNum;
                    lblDisplay.Text = Convert.ToString(answer);

                }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "MDAS Calculator", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void rbAddition_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult iExit;

            iExit = MessageBox.Show("Confirm if you want to exit", "MDAS Calculator",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (iExit == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtFirst.Text = "";
            txtSecond.Text = "";
            lblDisplay.Text = "";
        }
    }
}
