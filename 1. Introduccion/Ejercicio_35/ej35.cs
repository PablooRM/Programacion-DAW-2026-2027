/*
Ejercicio 35: Precio Seguro desde Input Crea un archivo ej35.cs que pida al usuario el precio de una compra. 
Usa decimal.TryParse() para convertirlo. 
Si es válido, muestra "Compra registrada: {precio}€". Si no, muestra "Error: introduces un precio no válido".
*/

using static System.Console;

WriteLine("Dime el precio de tu compra");
bool precioInputOk= decimal.TryParse(ReadLine() ?? "", out decimal precio);

string datosOk = precioInputOk ? $"Compra registrada: {precio}€": "Error: introduces un precio no válido";

WriteLine(datosOk);

WriteLine("");