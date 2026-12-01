/*
 * Estadísticas con ref
 * Implementa un procedimiento
 * void ActualizarStats(double valor, ref double suma, ref int count, ref double max, ref double min)
 * que actualice estadísticas con cada valor.
 * Procesa 5 valores que pida al usuario.
 */
using static System.Console;

double valor = 0;
double suma = 0;
int count = 0;
double? max = null; // inicializamos max y min como null para que no de error al calcularlos
double? min = null; // inicializamos max y min como null para que no de error al calcularlos

for (int i = 1; i <= 5; i++)
{
    WriteLine("Dime un valor");
    double.TryParse(ReadLine() ?? "", out valor);
    ActualizarStats(valor, ref suma, ref count, ref max, ref min);
}
WriteLine($"Suma: {suma}");
WriteLine($"Veces: {count}");
WriteLine($"Máximo: {max}");
WriteLine($"Mínimo: {min}");

// escribimos ? en los tipos de max y min para que no de error
void ActualizarStats(double valor, ref double suma, ref int count, ref double? max, ref double? min)
{
    suma += valor;
    count++;

    //si max es nulo o es menor que el valor introducido, guardar el valor introducido en max
    if (max == null || max < valor)
    {
        max = valor;
    }

    //si min es nulo o es mayor que el valor introducido, guardar el valor introducido en min
    if (min == null || min > valor)
    {
        min = valor;
    }
}