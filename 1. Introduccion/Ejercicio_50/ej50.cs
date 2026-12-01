/*Crea un archivo ej50.cs con 
bool reportado = false; bool advertido = false;. 
Un usuario es "baneado" si reportado || advertido. 
Expresa la condición de que NO es baneado usando De Morgan: `!(A || B) == !A && !B`. 
Muestra ambos resultados.
*/

using static System.Console;

bool reportado = false;
bool advertido = false;

bool esBaneado = reportado || advertido;

bool NoEsBaneado = !reportado && !advertido;

WriteLine(esBaneado);
WriteLine(NoEsBaneado);