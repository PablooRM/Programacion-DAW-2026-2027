/*
Ejercicio 36: ¿Puede Entrar al Premium? 
Crea un archivo ej36.cs con 
bool esSuscriptor = true; bool tieneEdad = true;. 
El usuario puede acceder al contenido premium SOLO si es suscriptor Y tiene edad suficiente. 
Usa && y muestra el resultado.
*/
using static System.Console;

bool esSuscriptor = true;
bool tieneEdad = true;

string puedeAcceder = esSuscriptor && tieneEdad ? $"Puedes acceder al contenido premium":"No puedes acceder al contenido premium";

WriteLine(puedeAcceder);