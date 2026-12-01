/*
Ejercicio 41: Precedencia Lógica En un IF 
Crea un archivo ej41.cs con bool c1 = true, c2 = false, c3 = true;. 
Evalúa !c1 || c2 && c3 y muestra el resultado. 
Explica en un comentario que && tiene prioridad sobre ||.
*/
using static System.Console;

bool c1 = true;
bool c2 = false;
bool c3 = true;
bool pruebaOperadores = !c1 || c2 && c3;

WriteLine(pruebaOperadores);

// && tiene prioridad sobre || pero como hay un ! tiene prioridad sobre el &&