using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PLACE_VALUE_GENERATOR
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void txtNumber_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string input = txtNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Please enter a number first!");
                return;
            }

            if (!long.TryParse(input, out _))
            {
                MessageBox.Show("Please enter whole numbers only.");
                return;
            }

            if (input.Length > 6)
            {
                MessageBox.Show("More than hundred thousands", "Limit Reached");
                return;
            }

            string result = "";
            string[] positions = {
                "Ones",
                "Tens",
                "Hundreds",
                "Thousands",
                "Ten Thousands",
                "Hundred Thousands"
            };

            int count = 0;
            for (int i = input.Length - 1; i >= 0; i--)
            {
                if (count < positions.Length)
                {
                    result += positions[count] + ": " + input[i] + "\n";
                }
                count++;
            }

            MessageBox.Show(result, "Place Value Generator");
        }
    }
}