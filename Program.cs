int number = 10, number_2 = 2, result = 0;

void add()
{
    result = number + number_2;
    Console.WriteLine($"{number} + {number_2} = {result}");
}

void subtract()
{
    result = number - number_2;
    Console.WriteLine($"{number} - {number_2} = {result}");
}

void mulitply()
{
    result = number * number_2;
    Console.WriteLine($"{number} * {number_2} = {result}");
}

void divide()
{
    result = number / number_2;
    Console.WriteLine($"{number} / {number_2} = {result}");
}

add();
subtract();
mulitply();
divide();