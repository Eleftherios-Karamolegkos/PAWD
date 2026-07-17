using System;
using System.Windows.Forms;
namespace calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
            
       private void Form1_Load(object sender, EventArgs e)
        {
            InitializeComponent();
        }

       private void button1_Click(object sender, EventArgs e)
       {
            Calculate("+");
       }

       private void button2_Click(object sender, EventArgs e)
       {
            Calculate("-");
       }

       private void button3_Click(object sender, EventArgs e)
        { 
            Calculate("*");
        }

       private void button4_Click(object sender, EventArgs e)
       {
            Calculate("/");
       }
       private void Calculate(string operation)
       {
            double num1, num2, result = 0;

            if (!double.TryParse(textBox1.Text, out num1) || !double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Please enter valid numbers!");
                return;
            }

            switch (operation)
            {
                case "+": result = num1 + num2; break;
                case "-": result = num1 - num2; break;
                case "*": result = num1 * num2; break;
                case "/":
                if (num2 == 0)
                {
                    MessageBox.Show("Cannot divide by zero!");
                    return;
                }
                    result = num1 / num2;
                    break;
                }

                textBox3.Text = result.ToString();
            }
        }         
    }