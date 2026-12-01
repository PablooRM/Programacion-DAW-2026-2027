/*
 * Ejercicio 14: Constantes de un Pokémon Crea un archivo ej14.cs con:
 * const int CP_MAX = 4144; (CP máximo en Pokémon GO)
 * const double PesoPikachu = 6.0;.
 * Declara una variable int cpActual = 1500; y muestra si el Pokémon puede ser
 * potenciado (cpActual < CP_MAX).
 */

/*
int cpActual=1500; 
const int CP_MAX = 4144;
const double PesoPikachu = 6.0;
Console.WriteLine(cpActual<CP_MAX ? "El pokémon puede ser potenciado":"No puede ser potenciado");
*/

int cpActual=1500;
const int CP_MAX = 4144;
const double PesoPikachu = 6.0;
bool sePotencia = cpActual<CP_MAX;
Console.WriteLine(sePotencia ? "El pokémon puede ser potenciado":"No puede ser potenciado");
