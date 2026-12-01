/*
Ejercicio 5: 
Calculadora de Edad en Días: Crea un archivo ej05.cs que 
pida al usuario su edad en años. Calcula y muestra cuántos días ha vivido 
aproximadamente (edad × 365). Usa interpolación para el 
mensaje: "Tienes {edad} años, que son aproximadamente {dias} días".
*/

Console.WriteLine("¿Cuántos años tienes?");
string edad = Console.ReadLine();
/*
convierto el string a byte aunque el string tenga un numerom porque C# tiene tipado fuerte y no me dejaba sin 
convertirlo y le pongo byte porque no hace falta poner un numero negativo ya que es la edad y uso un 
ushort para la edad porque el 127(maximo)x 365 daria 46.000 y entra dentro del rango de 65000 del ushort
*/
byte edadConvertida = byte.Parse(edad);
int diasVividos = edadConvertida*365;

Console.WriteLine($"Tienes {edad} años, que son aproximadamente {diasVividos} días");