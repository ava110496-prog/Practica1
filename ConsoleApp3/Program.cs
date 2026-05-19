float num1, num2, resultado;
char operador;

Console.WriteLine("Digite un numero: ");
num1 = float.Parse(Console.ReadLine());
Console.WriteLine("Digite otro numero: ");
num2 = float.Parse(Console.ReadLine());

Console.WriteLine("Digite la operación (+, -, *, /): ");
operador = char.Parse(Console.ReadLine());  
if (operador == '+')
{
    resultado = num1 + num2;
    Console.WriteLine("El resultado es: " + resultado);
}
else if (operador == '-')
{
    resultado = num1 - num2;
    Console.WriteLine("El resultado es: " + resultado);
}
else if (operador == '*')
{
    resultado = num1 * num2;
    Console.WriteLine("El resultado es: " + resultado);
}
else if (operador == '/')
{
    if (num2 != 0)
    {
        resultado = num1 / num2;
        Console.WriteLine("El resultado es: " + resultado);
    }
    else
    {
        Console.WriteLine("Error: No se puede dividir por cero.");
    }
}
else
{
    Console.WriteLine($"Operación no válida.");
}

