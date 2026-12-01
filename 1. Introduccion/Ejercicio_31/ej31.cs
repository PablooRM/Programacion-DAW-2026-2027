/*
Ejercicio 31: Conversión con Pérdida de Datos Crea un archivo ej31.cs 
que declare double precio = 19.99; y lo convierta a int con (int)precio. 
Muestra ambos valores. Explica por qué pierdes los decimales y en qué 
situaciones podría ser útil (ej: mostrar solo la parte entera de un precio).
*/

double precio = 19.99;
int precioConvertido = (int)precio;

Console.WriteLine($"Precio con double: {precio}");
Console.WriteLine($"Precio con int: {precioConvertido}");

//Lo pierdes porque el int no redondea, lo trunca y elimina los decimales
//Podria ser util para saber cuantas unidades completas puedes comprar de algo como BTC o entre cuantos se divide el botin