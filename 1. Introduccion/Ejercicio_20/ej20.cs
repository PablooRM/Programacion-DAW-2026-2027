/*
Ejercicio 20: Conversor de Monedas de Videojuego Crea un archivo ej20.cs que pida 
cuántos "oros" tiene el jugador (entero). En tu juego, 1000 oros = 1 diamante. 
Muestra cuántos diamantes puede obtener (división entera) y cuántos 
oros le sobran (módulo).
*/

using static System.Console;

WriteLine("Dime cuantos oros tienes");
bool orosInputOk= int.TryParse(ReadLine() ?? "", out int orosInput);

int diamantes= orosInput/1000;
int oroSobrante= orosInput%1000;

WriteLine(orosInputOk ? "Datos correctos" : "Has introducido algun dato incorrecto");

WriteLine($"Has conseguido: {orosInput}\nEso son: {diamantes} diamantes\nTe han sobrado {oroSobrante} oros");