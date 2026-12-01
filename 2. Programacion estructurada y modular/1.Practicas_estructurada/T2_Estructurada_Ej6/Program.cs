/*
 *Precio con IVA
 * Implementa un programa que pida el precio base de un producto.
 * Calcula el IVA (21%) y el precio final.
 * Muestra: "{precio}€ + {iva}€ IVA = {total}€".
 */
 using static System.Console;
 
 WriteLine("Dime el precio del producto");
 double.TryParse(ReadLine() ?? "", out double precio);

 double iva = precio * 0.21;
 double total = precio * iva;
 
 WriteLine($"{precio}€ + {iva}€ IVA = {total}€");