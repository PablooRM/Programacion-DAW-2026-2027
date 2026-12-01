/*
Crea un archivo `ej48.cs` que declare una tupla `(string nombre, int nivel, int puntos)` 
con los datos de un jugador. Muestra los valores con `Item1`, `Item2`, `Item3` y también con nombres. 
Desestructura la tupla en variables individuales y muestra el resultado.
*/
using static System.Console;

(string nombre, int nivel, int puntos) jugador = ("Pablo", 100, 999);

WriteLine($"Nombre mostrado con items: {jugador.Item1}");
WriteLine($"Nivel mostrado con items: {jugador.Item2}");
WriteLine($"Puntos mostrados con items: {jugador.Item3}");

WriteLine("--------------------------------------------");

WriteLine($"Nombre mostrado con nombres: {jugador.nombre}");
WriteLine($"Nivel mostrado con nombres: {jugador.nivel}");
WriteLine($"Puntos mostrados con nombres: {jugador.puntos}");

WriteLine("--------------------------------------------");

(string nombreJugador, int nivelJugador, int puntosJugador) = jugador;

WriteLine($"Mostrando tupla desestructurada: Nombre: {nombreJugador}, Nivel: {nivelJugador}, Puntos: {puntosJugador}");

