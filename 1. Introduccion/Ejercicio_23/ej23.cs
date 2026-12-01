/*
Ejercicio 23: Precio con IVA de una Skin Crea un archivo ej23.cs que pida el precio base de una skin (decimal). 
Calcula el IVA (21%) y el precio final. Muestra: "Skin: {precio}€ + {iva}€ IVA = {precioFinal}€".
*/
using static System.Console;

WriteLine("Dime el precio base de la skin");
bool precioBaseOk = decimal.TryParse(ReadLine() ?? "", out decimal precio);

decimal iva=precio*21/100;
decimal precioFinal=precio+iva;

WriteLine($"Skin: {precio}€ + {iva}€ IVA = {precioFinal}€");