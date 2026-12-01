/*
 Ejercicio 10: Redes Sociales: Likes y Comentarios Crea un archivo ej10.cs que declare 
 int likes = 15420; int comentarios = 347; bool esPublico = true;. 
 Calcula la tasa de interacción: comentarios * 100.0 / likes. Muestra los datos y 
 la tasa con 2 decimales.
 */

int likes = 15420;
int comentarios = 347;
bool esPublico = true;

Console.WriteLine($"Tienes {likes} likes, {comentarios} comentarios y el perfil {(esPublico?"es":"no es")} público.");
Console.WriteLine($"La tasa de interacción es: {comentarios*100.0/likes:F2}");