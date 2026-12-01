/*
 * Suma de Rango
 * Implementa una función int SumarRango(int inicio, int fin)
 * que devuelva la suma de todos los números comprendidos
 * entre inicio y fin (ambos incluidos).
 * Pide el rango y muestra el resultado.
 */
 using static System.Console;

 int num1 = 0;
 int num2 = 0;

pedirDatos(ref num1, ref num2);
validarDatos(ref num1, ref num2);
int resultado = sumarRango(num1, num2);
mostrarResultado(resultado);
 
void pedirDatos(ref int numero1, ref int numero2)
{
    bool inputOK = false;
    bool inputOK2 = false;
    
    do
    {
        WriteLine("Dime el primer numero del rango");
        inputOK = int.TryParse(ReadLine() ?? "", out numero1);

        if (!inputOK)
        {
            WriteLine("Valor introducido incorrecto");
        }
    } while (!inputOK);
    
    do
    {
        WriteLine("Dime el segundo numero del rango");
        inputOK2 = int.TryParse(ReadLine() ?? "", out numero2);

        if (!inputOK2)
        {
            WriteLine("Valor introducido incorrecto");
        }
    } while (!inputOK2);
}

void validarDatos(ref int numInicial, ref int numFinal)
{
    do
    {
        if (numInicial > numFinal)
        {
            WriteLine("El numero inicial no puede ser mas grande que el final");
            pedirDatos(ref numInicial, ref numFinal);
        }
    } while (numInicial > numFinal);
}

int sumarRango(int inicio, int fin)
{
    int suma = 0;
    
    for (int i = inicio; i <= fin; i++)
    {
        suma += i;
    }
    return suma;
}

void mostrarResultado(int resultadoRecibido)
{
    WriteLine(resultadoRecibido);
}