/*
Ejercicio 8: Conociendo los Tipos Numéricos Crea un archivo ej08.cs que muestre una 
tabla con los tipos numéricos de C#: sbyte, byte, short, ushort, int, uint, long, ulong, float, 
double, decimal. Para cada uno, muestra su tamaño en bytes, valor mínimo y máximo usando 
las constantes del sistema (ej: int.MinValue).
 */

Console.WriteLine($"|    Tipo    |  Tamaño  |           V. Mínimo           |           V. Máximo           |");
Console.WriteLine($" ---------------------------------------------------------------------------------------");
Console.WriteLine($"| {"sbyte",-10} |   {sizeof(sbyte), -14}   |             {sbyte.MinValue, -14}    |             {sbyte.MaxValue, -11}       |");
Console.WriteLine($"| {"byte",-11}|   {sizeof(byte), -13}    |             {byte.MinValue}  | {byte.MaxValue}  |");
Console.WriteLine($"| {"short",-10} |   {sizeof(short), -14}   |             {short.MinValue} | {short.MaxValue} |");
Console.WriteLine($"| {"ushort",-10} |   {sizeof(ushort),-14}   |             {ushort.MinValue} | {ushort.MaxValue} |");
Console.WriteLine($"| {"int",-10} |   {sizeof(int),-14}   |            {int.MinValue} | {int.MaxValue} |");
Console.WriteLine($"| {"uint",-10} |   {sizeof(uint),-14}   |             {uint.MinValue} | {uint.MaxValue} |");
Console.WriteLine($"| {"long",-10} |   {sizeof(long),-14}   |            {long.MinValue} | {long.MaxValue} |");
Console.WriteLine($"| {"ulong",-10} |   {sizeof(ulong),-14}   |             {ulong.MinValue} | {ulong.MaxValue} |");
Console.WriteLine($"| {"float",-10} |   {sizeof(float),-14}   |             {float.MinValue} | {float.MaxValue} |");
Console.WriteLine($"| {"double",-10} |   {sizeof(double), -14}   |             {double.MinValue, -10} | {double.MaxValue, -10} |");
Console.WriteLine($"|{"decimal",-10}  |   {sizeof(decimal),-14}   |             {decimal.MinValue, -2} | {decimal.MaxValue} |");