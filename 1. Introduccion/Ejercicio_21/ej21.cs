/*
Ejercicio 21: Registro de Usuario Crea un archivo ej21.cs que pida nombre, email y contraseña. 
Muestra un resumen con interpolación. 
Explica en un comentario por qué NUNCA se deberían mostrar las contraseñas en producción.
*/
using static System.Console;

WriteLine("Dime cuál es tu nombre");
string nombre=ReadLine() ?? "";
WriteLine("Dime cuál es tu email");
string email=ReadLine() ?? "";
WriteLine("Dime tu contraseña");
string contraseña=ReadLine() ?? "";

WriteLine($"Tu nombre es: {nombre}");
WriteLine($"Tu correo es: {email}");
WriteLine($"Tu contraseña es: {contraseña}");

//no se deberian mostrar las contraseñas porque al inspeccioanr la web se podrían ver y son confidenciales
