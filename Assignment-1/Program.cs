namespace Assignment_1;

class Program
{
    static void Main(string[] args)
    {
        string? input;
        if (args.Length > 0)
        {
            input = string.Join("", args);
        }
        else
        {
            Console.WriteLine("Enter an arithmetic example");
            input = Console.ReadLine();
        }

        Tokenizer tokenizer = new Tokenizer();
        if (input != null)
        {
            MyQueue queueInput = tokenizer.Tokenize(input);

            RpnConverter converter = new RpnConverter();
            MyQueue queueOutput = converter.Convert(queueInput);

            Calculator calc = new Calculator();
            double result = calc.Calculate(queueOutput);
        
            Console.WriteLine($"Result: {result}");
        }
    }
}