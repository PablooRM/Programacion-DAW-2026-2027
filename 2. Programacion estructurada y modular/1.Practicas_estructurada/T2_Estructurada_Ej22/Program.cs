/*
 * Menú Repetitivo Implementa un programa con do-while que muestre un menú:
 * 1=Jugar, 2=Opciones, 3=Salir.
 * Si elige 3, se sale. Si no, vuelve a mostrar el menú.
 */
using static System.Console;

string opcion = "";
 
do
{
    WriteLine("==== Menú ====");
    WriteLine("1. Jugar");
    WriteLine("2. Opciones");
    WriteLine("3. Salir");
    opcion = ReadLine() ?? "";
    
    WriteLine($"Has seleccionado la opción: {opcion}");

} while (opcion != "3");

WriteLine("Has salido del menú");