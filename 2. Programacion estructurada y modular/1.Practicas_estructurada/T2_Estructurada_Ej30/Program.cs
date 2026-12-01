/*
 * Buscar con Bandera
 * Implementa un programa con
 * bool encontrado = false;
 * y un número objetivo 23.
 * Usa un while pidiendo números al usuario hasta que escriba 23.
 * Cuando lo encuentre, muestra "¡Encontrado!".
 */
using static System.Console;

bool encontrado = false;
int objetivo = 23;

while (!encontrado)
{
    WriteLine("Dime un numero, veamos si aciertas!!");
    bool inputOk = int.TryParse(ReadLine() ?? "", out int numero);

    if (inputOk && numero != 23)
    {
        WriteLine("¡Casi, Sigue intentandolo!");
        WriteLine("==== Nuevo intento ====");
    }
    else if (!inputOk)
    {
        WriteLine("Introduce números, no letras!!");
        WriteLine("==== Nuevo intento ====");
    }
    else
    {
        WriteLine("¡Encontrado!");
        encontrado = true;
    }
}