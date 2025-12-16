Start:

Console.WriteLine("Welcome to my Calculator Interface");
Console.WriteLine(" + for addition");
Console.WriteLine(" * for multiplication");
Console.WriteLine(" - for subtraction");
Console.WriteLine(" / for division");
Console.WriteLine(" q to quit");

string operation = Console.ReadLine();

if (operation == "q")
{
    goto End;
}

Console.WriteLine("Please enter the first number:");
double firstNumber = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Please enter the second number:");
double secondNumber = Convert.ToDouble(Console.ReadLine());

switch (operation)
{
    case "+":
        Console.WriteLine($"Result: {firstNumber + secondNumber}");
        break;

    case "-":
        Console.WriteLine($"Result: {firstNumber - secondNumber}");
        break;

    case "*":
        Console.WriteLine($"Result: {firstNumber * secondNumber}");
        break;

    case "/":
        if (secondNumber == 0)
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
        }
        else
        {
            Console.WriteLine($"Result: {firstNumber / secondNumber}");
        }
        break;

    default:
        Console.WriteLine("Invalid operation.");
        break;
}

Console.WriteLine("\nPress any key to continue...");
Console.ReadKey();
Console.Clear();

goto Start;

End:
Console.WriteLine("Calculator closed.");
