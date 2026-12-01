/*
Ejercicio 24: Resumen de Compra en Steam Crea un archivo ej24.cs que pida el 
precio de un juego y la cantidad de juegos. Calcula el subtotal, el descuento del 10% 
si se gastan más de 50€, y el total final. Muestra el desglose.
*/

using static System.Console;

WriteLine("Dime el precio del juego");
bool precioInputOk= decimal.TryParse(ReadLine() ?? "", out decimal precioInput);

WriteLine("Dime la cantidad de juegos");
bool cantidadJuegosInputOk = int.TryParse(ReadLine() ?? "", out int cantidadJuegos);

decimal subTotal = precioInput*cantidadJuegos;
decimal precioDescuento= subTotal*10/100;

decimal PrecioFinal= subTotal > 50 ? (subTotal-precioDescuento):subTotal;

WriteLine($"Precio del juego: {precioInput}");
WriteLine($"Cantidad de juegos: {cantidadJuegos}");
WriteLine(subTotal>50 ? $"Has recibido un descuento del 10% al haber gastado mas de 50e. Precio final: {PrecioFinal}": $"Precio final: {subTotal}");
