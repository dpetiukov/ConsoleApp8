Console.WriteLine("Please insert first number: ");
int firstNumber = int.Parse(Console.ReadLine());
Console.WriteLine("Please insert second number: ");
int secondNumber = int.Parse(Console.ReadLine());
for (int i = firstNumber; i <= secondNumber; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}
