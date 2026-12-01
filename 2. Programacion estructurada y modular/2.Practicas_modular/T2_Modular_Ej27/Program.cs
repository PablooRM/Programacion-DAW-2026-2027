/*
Factorial Recursivo vs Iterativo
Implementa el factorial de dos formas:
una función recursiva int FactorialRecursivo(int n)
y una función iterativa int FactorialIterativo(int n) con un for.
Prueba ambas con los mismos valores (5, 10, 0)
y comprueba que dan el mismo resultado.
Reflexiona: ¿cuál es más legible? ¿Cuál es más eficiente?
 */
 using static System.Console;

WriteLine(FactorialRecursivo(5)); 
WriteLine(FactorialIterativo(5)); 
WriteLine("-------------");

WriteLine(FactorialRecursivo(10)); 
WriteLine(FactorialIterativo(10));
WriteLine("-------------");

WriteLine(FactorialRecursivo(0)); 
WriteLine(FactorialIterativo(0)); 

//recursivo
//es mas legible
int FactorialRecursivo(int n)
{
    if (n <= 1) return 1;  // Caso base: parada
    return n * FactorialRecursivo(n - 1);  // Llamada recursiva
}

//iterativo
//es mas eficiente ya que no tiene que hacer ninguna llamada por cada paso
int FactorialIterativo(int n)
{
    int factorial = 1 ;

    for (int i = n; i >= 1; i--)
    {
        factorial *= i;
    }
    return factorial;
}


