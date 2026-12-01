/*
Crea un archivo `ej47.cs` que defina un struct `Pokemon` 
con campos: `string Nombre`, `int Nivel`, `int CP`, `TipoPokemon Tipo` (reutiliza el enum del ejercicio anterior). 
Crea dos instancias, cópia una en otra, modifica la copia y muestra que la original NO cambia.
*/
using static System.Console;

Pokemon PkmOriginal;
PkmOriginal.Nombre = "Squirtle";
PkmOriginal.Nivel = 50;
PkmOriginal.CP = 200;
PkmOriginal.Tipo = TipoPokemon.Agua;


Pokemon PkmCopia;
PkmCopia = PkmOriginal;

PkmCopia.Nombre = "Charmander";
PkmCopia.Nivel = 50;
PkmCopia.CP = 220;
PkmCopia.Tipo = TipoPokemon.Fuego;


WriteLine($"El nombre del pokemon original es: {PkmOriginal.Nombre}");
WriteLine($"El nombre de la copia es: {PkmCopia.Nombre}");
enum TipoPokemon {Fuego, Agua, Planta, Electrico};
struct Pokemon
{
    public string Nombre;
    public int Nivel;
    public int CP;
    public TipoPokemon Tipo;
}
