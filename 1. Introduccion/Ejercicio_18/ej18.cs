/*
Crea un archivo `ej18.cs` que pida al usuario el nombre de su personaje y su 
clase (guerrero, mago, arquero). Muestra: "¡{nombre}, el {clase}, ha entrado 
al mundo de Azeroth!".
*/

using static System.Console;

WriteLine("Dime el nombre de tu personaje");
string nombre = ReadLine() ?? "";

WriteLine($"{nombre}, el {Clase.Guerrero}, ha entrado al mundo de Azeroth!");


//Hay que usar PascalCase como nombre de enum o da un warning en los nombres de miembro(guerrero, etc) también
enum Clase { Guerrero, Mago, Arquero }