/*
 * Tabla de Multiplicar
 * Implementa un programa que pida un número.
 * Usa un for del 1 al 10 para mostrar su tabla de multiplicar.
 */
 using static System.Console;
 
 WriteLine("Dime un numero (1-10)");
 bool inputOk = int.TryParse(ReadLine() ?? "", out int numeroInput);

 if (inputOk && numeroInput > 0 && numeroInput <= 10)
 {
     for (int i= 1; i <= 10; i++)
     {
         WriteLine(numeroInput*i);
     }
 }
 else
 {
     WriteLine("Introduce un numero que esté dentro del rango");
 }