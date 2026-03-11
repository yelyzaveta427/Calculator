namespace Assignment_1;

public class Calculator
{
    public double Calculate(MyQueue queueRpn)
    {
        MyDoubleStack stack = new MyDoubleStack();
        while (!queueRpn.IsEmpty())
        {
            var token = queueRpn.Remove();
            if (double.TryParse(token, out double number))
            {
                stack.Push(number);
            }
            else
            {
                if (token == "sin" || token == "cos")
                {
                    double operand = stack.Pop();
                    double res = 0;
                    if (token == "sin") res = Math.Sin(operand);
                    else if (token == "cos") res = Math.Cos(operand);
                    stack.Push(res);
                }
                else if (token == "!")
                {
                    double operand = stack.Pop();
                    double resul = 0;
                    resul = CalculateFactorial(operand);
                    stack.Push(resul);
                }
                else
                {
                    double operand2 = stack.Pop();
                    double operand1 = stack.Pop();
                    double result = 0;
                    switch (token)
                    {
                        case "+": result = operand1 + operand2; break;
                        case "-": result = operand1 - operand2; break;
                        case "*": result = operand1 * operand2; break;
                        case "/":
                            if (operand2 == 0) throw new Exception("Division by zero!");
                            result = operand1 / operand2; break;
                        case "^":
                            result = Math.Pow(operand1, operand2); break;
                        case "max": result = Math.Max(operand1, operand2); break;
                        case "min": result = Math.Min(operand1, operand2); break;
                    }

                    stack.Push(result);
                }
                

            }
        }

        return stack.Pop();
    }

    private double CalculateFactorial(double operand)
    {
        if (operand < 0) throw new Exception("You cannot take factorial from a number < 0");
        if (operand == 0 || operand == 1) return 1;
        double result = 1;
        for (int i = 2; i <= operand; i++)
        {
            result *= i;
        }

        return result;
    }
}