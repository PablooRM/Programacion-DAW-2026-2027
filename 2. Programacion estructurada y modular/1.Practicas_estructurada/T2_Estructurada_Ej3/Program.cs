/*
 * Ejercicio 3: Inventario de Videojuego
 * Implementa un programa con variables para un inventario:
 * int pociones = 5; int espadas = 2; int monedas = 1500;.
 * Muestra el inventario. Luego suma 3 pociones y resta 200 monedas.
 * Muestra el actualizado. Documenta el código con comentarios que expliquen cada operación.
 */
 using static System.Console;
 
 int pociones = 5; 
 int espadas = 2; 
 int monedas = 1500;

WriteLine($"Inventario:\nPociones: {pociones}\nEspadas: {espadas}\nMonedas: {monedas}");

pociones += 3; //sumamos 3 pociones
monedas -= 200; //restamos 200 monedas
 WriteLine("-----------------");

WriteLine($"Inventario Actualizado:\nPociones: {pociones}\nEspadas: {espadas}\nMonedas: {monedas}");


 