/*
 *Descuento por Compra
 * Implementa un programa que pida el total de la compra.
 * Si es > 100€, aplica 10% de descuento.
 * Si es > 50€, aplica 5%. Si no, sin descuento.
 * Muestra el descuento y el total final.
 */
 using static System.Console;
 
 WriteLine("Dime el precio total de tu compra");
 bool inputOk = decimal.TryParse(ReadLine() ?? "", out decimal precioCompra);

 if (inputOk && precioCompra > 0)
 {
     if (precioCompra > 100)
     {
         decimal descuento = precioCompra * 0.10m;
         decimal precioFinal = precioCompra - descuento;
         WriteLine($"Te has gastado:\n{precioCompra}e\nDescuento de: {descuento}e\nPrecio final: {precioFinal}");
     }
     else if (precioCompra > 50)
     {
         decimal descuento = precioCompra * 0.05m;
         decimal precioFinal = precioCompra - descuento;
         WriteLine($"Te has gastado:\n{precioCompra}e\nDescuento de: {descuento}e\nPrecio final: {precioFinal}");
     }
     else
     {
         decimal descuento = 0m;
         decimal precioFinal = precioCompra - descuento;
         WriteLine($"Te has gastado:\n{precioCompra}e\nDescuento de: {descuento}e\nPrecio final: {precioFinal}");
     }
     
 }
 else
 {
     WriteLine("Valor introducido incorrecto");
 }