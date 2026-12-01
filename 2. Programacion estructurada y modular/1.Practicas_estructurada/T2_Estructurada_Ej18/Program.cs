/*
 * Menú con Opciones
 * Implementa un programa que muestre un menú:
 * 1=Jugar, 2=Opciones, 3=Salida.
 * Pide una opción y muestra qué se ha seleccionado.
 * Si no es válida, muestra "Opción no válida".
 */
 using static System.Console;
WriteLine("=== Menú ===");
WriteLine("1 = Jugar");
WriteLine("2 = Opciones");
WriteLine("3 = Salida");

WriteLine("Elige una opción ");

if (int.TryParse(ReadLine() ?? "", out int numeroInput) && numeroInput >= 1 && numeroInput <= 3)
{
    string opcion = "";
    
    switch (numeroInput)
    {
        case 1:
            opcion = "Jugar";
            break;
        case 2:
            opcion = "Opciones";
            break;
        case 3:
            opcion = "Salida";
            break;
    }
    WriteLine($"Has elegido la opción de: {opcion}");
}
else
{
    WriteLine("Opción no válida");
}
 