int result = 0;

void add(int number, int number_2)
{
    result = number + number_2;
    Console.WriteLine($"{number} + {number_2} = {result}");
}
void subtract(int number, int number_2)
{
    result = number - number_2;
    Console.WriteLine($"{number} - {number_2} = {result}");
}
void multiply(int number, int number_2)
{
    result = number * number_2;
    Console.WriteLine($"{number} * {number_2} = {result}");
}
void divide(int number, int number_2)
{
    result = number / number_2;
    Console.WriteLine($"{number} / {number_2} = {result}");
}
add(10, 20);
