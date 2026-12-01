/*
 *Ternario con Operación
 * Implementa un programa que pida dos números y una operación (+, -).
 * Usa un ternario para mostrar el resultado según la operación elegida.
 */
 using static System.Console;
 
 WriteLine("Dime el primer número");
 bool inputOk = int.TryParse(ReadLine() ?? "", out int numero1);
 
 WriteLine("Dime el segundo número");
 bool inputOk2 = int.TryParse(ReadLine() ?? "", out int numero2);
 
 WriteLine("Dime que operacion quieres realizar (+ o -)");
 string operacion = ReadLine() ?? "";

 //pongo el OR entre parentesis por el orden de las operaciones
 if (inputOk && inputOk2 && (operacion == "+" || operacion == "-"))
 {
     WriteLine(operacion == "+" ? $"{numero1 + numero2}": $"{numero1 - numero2}");
 }
 else
 {
     WriteLine("Datos introducidos incorrectos");
 }