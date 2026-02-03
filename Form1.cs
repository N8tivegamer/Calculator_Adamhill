using System;

namespace Calculator_Adamhill
{
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
        }

        private void CE_Click(object sender, EventArgs e)
        {
            result.Text = "";
        }

        private void Divied_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "/";
        }

        private void multiply_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "*";
        }

        private void minus_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "-";
        }

        private void seven_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "7";
        }

        private void eight_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "8";
        }

        private void nine_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "9";
        }

        private void plus_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "+";
        }

        private void four_Click(object sender, EventArgs e)
        {

            if (result.Text == "Error") result.Text = "";
            result.Text += "4";
        }

        private void five_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "5";
        }

        private void six_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "6";
        }

        private void one_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "1";
        }

        private void two_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "2";
        }

        private void three_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "3";
        }



        private void zero_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += "0";
        }

        private void del_Click(object sender, EventArgs e)
        {
            if (result.Text == "Error") result.Text = "";
            result.Text += ".";
        }

        private void butto_Click(object sender, EventArgs e)
        {
            try
            {
                object calculation = new System.Data.DataTable().Compute(result.Text, "");
                result.Text = calculation.ToString();
            }
            catch (Exception ex)
            {
                result.Text = "Error";
            }
        }
    }
}
