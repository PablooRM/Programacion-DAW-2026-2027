/*
Crea un archivo `ej46.cs` que defina `enum TipoPokemon { Fuego, Agua, Planta, Electrico }`. 
Declara una variable, asígnale `TipoPokemon.Fuego` y muestra su nombre y valor numérico. 
Usa un ternario para mostrar: "Fuego es fuerte contra Planta, débil contra Agua".
*/

using static System.Console;

TipoPokemon MiPokemon = TipoPokemon.Fuego;

WriteLine($"El tipo de mi pokemon es: {MiPokemon}");
WriteLine($"Y su valor numerico es: {(int)MiPokemon}");

WriteLine(MiPokemon == TipoPokemon.Fuego 
    ? $"{MiPokemon} es fuerte contra Planta, débil contra Agua" 
    : "");

enum TipoPokemon {Fuego, Agua, Planta, Electrico};