/*
 * Factorial
 * Implementa un programa que pida un número.
 * Usa un for para calcular su factorial (n × (n-1) × (n-2) × ... × 1).
 * Documenta la función con un comentario que explique qué es el factorial.
 */
 using static System.Console;

WriteLine("Dime un numero para calcular su factorial ");
bool inputOk = int.TryParse(ReadLine() ?? "", out int numeroInput);

int suma = 1;

if (inputOk)
{
    for (int i = numeroInput; i >= 1; i--)
    {
        suma *= i;
    }

    WriteLine($"El factorial de {numeroInput} es: {suma}");
}
else
{
    WriteLine("Valores introducidos incorrectos");
}
