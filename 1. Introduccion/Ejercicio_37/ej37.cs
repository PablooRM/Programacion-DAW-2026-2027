/*
Ejercicio 37: Notificación Push 
Crea un archivo ej37.cs con bool tieneNotificaciones = false;. 
Si NO tiene notificaciones activadas, muestra "Activa las notificaciones para no perderte nada". 
Usa el operador !.
*/
using static System.Console;

bool tieneNotificaciones = false;

string mensaje = !tieneNotificaciones ? $"Activa las notificaciones para no perderte nada":"Notificaciones activadas";

WriteLine(mensaje);