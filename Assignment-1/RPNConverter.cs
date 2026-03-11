namespace Assignment_1;

public class RpnConverter
{
    public MyQueue Convert(MyQueue inputTokens)
    {
        var queueOutput = new MyQueue();
        var stackOperator = new MyStack();

        while (!inputTokens.IsEmpty())
        {
            var token = inputTokens.Remove();
            if (token != null && IsNumber(token))
            {
                queueOutput.Add(token);
            }
            else if (token == "(")
            {
                stackOperator.Push(token);
            }

            else if (token == ")")
            {
                while (!stackOperator.IsEmpty() && stackOperator.Peek() != "(")
                {
                    queueOutput.Add(stackOperator.Pull());
                }

                stackOperator.Pull();
                if (!stackOperator.IsEmpty() && IsFunction(stackOperator.Peek()))
                {
                    queueOutput.Add(stackOperator.Pull());
                }
            }
            else if (token == ",")
            {
                while (!stackOperator.IsEmpty() && stackOperator.Peek() != "(")
                {
                    queueOutput.Add(stackOperator.Pull());
                }
            }
            
            else
            {
                while (!stackOperator.IsEmpty() && stackOperator.Peek() != "(" &&
                       GetPriority(stackOperator.Peek()) >= GetPriority(token))
                {
                    queueOutput.Add(stackOperator.Pull());
                }

                if (token != null) stackOperator.Push(token);
            }
        }

        while (!stackOperator.IsEmpty())
        {
            queueOutput.Add(stackOperator.Pull());
        }

        return queueOutput;
    }
    
    
    public int GetPriority(string? op)
    {
        if (op == "-" || op == "+") return 1;
        else if (op == "*" || op == "/") return 2;
        else if (op == "^") return 3;
        else if (op == "sin" || op == "cos" || op == "max" || op == "min") return 4;
        else if (op == "!") return 5;
        return 0;
    }

    public bool IsNumber(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return false;
        else if (char.IsLetter(token[0])) return false;
        else if (char.IsDigit(token[0])) return true;
        else if (token.Length > 1 && token[0] == '-' && char.IsDigit(token[1])) return true;
        return false;
    }
    private bool IsFunction(string? token)
    {
        return token == "sin" || token == "cos" || token == "max" || token == "min";
    }
}