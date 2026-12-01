/*
Crea un archivo `ej44.cs` con `int? puntuacion = null;` (simulando que un jugador aún no ha puntuado). 
Usa `??` para asignar 0 si es null. 
Luego verifica si la puntuación es par o impar. 
Qué necesitas aquí: Nullable int, `??`, módulo `%` y comparación.
*/
using static System.Console;

int? puntuacion = null;
int puntuacionControlada = puntuacion ?? 0;

int restoDiv = puntuacionControlada % 2;
bool esPar = restoDiv == 0 ? true:false;

string verParImpar = esPar ? "La puntuacion es par": "La puntuacion es impar";

WriteLine(verParImpar);