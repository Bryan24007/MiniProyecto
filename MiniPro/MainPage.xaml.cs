using System.Linq.Expressions;
using System.Text.RegularExpressions;
using Microsoft.Maui.Controls;


namespace MiniPro
{
    public partial class MainPage : ContentPage
    {
        string currentInput = "";

        public MainPage()
        {
            InitializeComponent();
        }
        void UpdateDisplay() => displayLabel.Text = currentInput;
        private void Button_Clicked(object sender, EventArgs e)
        {
            
        }

        private void Button_num(object sender, EventArgs e) 
        {
            var digit = ((Button)sender).Text;
            currentInput += digit;
            UpdateDisplay();
        }

        private void Button_clean(object sender, EventArgs e)
        {
            currentInput = "";
            UpdateDisplay();
        }

        private void Button_op(object sender, EventArgs e)
        {
            var op = ((Button)sender).Text;
            if (Regex.IsMatch(currentInput, @"[\+\−×÷%]$")) return; 
            currentInput += $" {op} ";
            UpdateDisplay();
        }

        double EvaluateExpression(string expr)
        {
            var tokens = Regex.Split(expr, @"(?<=[\+\-\*/])|(?=[\+\-\*/])")
                              .Select(t => t.Trim())
                              .Where(t => !string.IsNullOrEmpty(t))
                              .ToList();

            
            for (int i = 0; i < tokens.Count; i++)
            {
                if (tokens[i] == "*" || tokens[i] == "/")
                {
                    double left = double.Parse(tokens[i - 1]);
                    double right = double.Parse(tokens[i + 1]);
                    double result = tokens[i] == "*" ? left * right : left / right;

                    tokens[i - 1] = result.ToString();
                    tokens.RemoveAt(i);     
                    tokens.RemoveAt(i);     
                    i--; 
                }
            }

           
            double final = double.Parse(tokens[0]);
            for (int i = 1; i < tokens.Count; i += 2)
            {
                string op = tokens[i];
                double num = double.Parse(tokens[i + 1]);
                final = op == "+" ? final + num : final - num;
            }

            return final;
        }

        private void Button_Resultado(object sender, EventArgs e)
        {
            try
            {
                string expression = currentInput
                    .Replace("X", "*")
                    .Replace("÷", "/")
                    .Replace("−", "-")
                    .Replace("%", "/100");

                if (Regex.IsMatch(expression, @"[a-zA-Z]"))
                {
                    displayLabel.Text = "Error";
                    currentInput = "";
                    return;
                }

                if (Regex.IsMatch(expression, @"/\s*0(\D|$)"))
                {
                    displayLabel.Text = "No se puede divir por 0";
                    currentInput = "";
                    return;
                }

                double result = EvaluateExpression(expression);
                displayLabel.Text = result.ToString();
                currentInput = result.ToString();
            }
            catch
            {
                displayLabel.Text = "Error";
                currentInput = "";
            }


        }
        
        private void Button_borrar(object sender, EventArgs e)
        {
            if (currentInput.Length > 0)
                currentInput = currentInput.Remove(currentInput.Length - 1);
            UpdateDisplay();
        }
    
    }


}
