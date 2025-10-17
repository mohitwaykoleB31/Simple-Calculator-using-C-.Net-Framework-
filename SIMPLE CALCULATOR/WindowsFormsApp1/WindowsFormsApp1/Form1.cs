using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void Number_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            
            if (OUTPUT.Text == "0" && b.Text != ".")
                OUTPUT.Text = b.Text;
            else
                OUTPUT.Text += b.Text;
        }

        
        private void Operator_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            string op = b.Text; 

           
            if (INPUT.Text.EndsWith("="))
            {
                INPUT.Text = "";
            }

            
            if (!string.IsNullOrEmpty(OUTPUT.Text) && OUTPUT.Text != "0")
            {
                INPUT.Text += OUTPUT.Text;
            }
            else
            {
              //NUll

            }

           
            if (INPUT.Text == "")
                INPUT.Text = "0";


            char last = INPUT.Text.Length > 0 ? INPUT.Text[INPUT.Text.Length - 1] : '\0';
            if (last == '+' || last == '-' || last == '×' || last == '÷')
            {
                INPUT.Text = INPUT.Text.Substring(0, INPUT.Text.Length - 1) + op;
            }
            else
            {
                INPUT.Text += op;
            }

            

            OUTPUT.Text = "0";
        }

      

        private void Parenthesis_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            string p = b.Text; 


            if (INPUT.Text.EndsWith("="))
                INPUT.Text = "";

            if (p == "(")
            {
                
                if (!string.IsNullOrEmpty(OUTPUT.Text) && OUTPUT.Text != "0")
                {
                    INPUT.Text += OUTPUT.Text + "*(";
                }
                else
                {
                    
                    char last = INPUT.Text.Length > 0 ? INPUT.Text[INPUT.Text.Length - 1] : '\0';
                    if (char.IsDigit(last) || last == ')')
                        INPUT.Text += "*(";
                    else
                        INPUT.Text += "(";
                }

                OUTPUT.Text = "0";
            }
            else 
            {
                
                if (!string.IsNullOrEmpty(OUTPUT.Text) && OUTPUT.Text != "0")
                {
                    INPUT.Text += OUTPUT.Text + ")";
                }
                else
                {
                    INPUT.Text += ")";
                }

                OUTPUT.Text = "0";
            }
        }

       
        private void ButtonEqual_Click(object sender, EventArgs e)
        {
            try
            {
                
                string expr = INPUT.Text;
                if (!string.IsNullOrEmpty(OUTPUT.Text) && OUTPUT.Text != "0")
                    expr += OUTPUT.Text;

                
                if (string.IsNullOrWhiteSpace(expr))
                    return;

                
                while (expr.Length > 0)
                {
                    char last = expr[expr.Length - 1];
                    if (last == '+' || last == '-' || last == '×' || last == '÷' || last == '*' || last == '/')
                        expr = expr.Substring(0, expr.Length - 1);
                    else
                        break;
                }

                if (expr.Length == 0)
                    return;

                
                expr = expr.Replace("×", "*").Replace("÷", "/");

                
                var resultObj = new DataTable().Compute(expr, "");
                string resultStr = resultObj.ToString();

                OUTPUT.Text = resultStr;
                INPUT.Text = expr + " =";
            }
            catch
            {
                MessageBox.Show("Invalid expression", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void ButtonClear_Click(object sender, EventArgs e)
        {
            OUTPUT.Text = "0";
            INPUT.Text = "";
        }

        
        private void ButtonBack_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(OUTPUT.Text) && OUTPUT.Text.Length > 1)
                OUTPUT.Text = OUTPUT.Text.Substring(0, OUTPUT.Text.Length - 1);
            else
                OUTPUT.Text = "0";
        }
    }
}
