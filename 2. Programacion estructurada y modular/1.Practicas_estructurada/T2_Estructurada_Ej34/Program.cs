/*
 * Contar Dígitos
 * Implementa un programa que pida un número entero.
 * Usa un for con divisiones sucesivas por 10 para contar cuántos dígitos tiene.
 */
 using static System.Console;
 
 WriteLine("Dime un numero entero");
 bool inputOk = int.TryParse(ReadLine() ?? "", out int numeroInput);

 int dividendo = numeroInput;
 int contador;

 if (inputOk)
 {
     for (contador = 0; dividendo >= 1; contador++)
     {
         dividendo /= 10;
     }
     WriteLine($"El número introducido tiene: {contador} dígitos");
 }
 else
 {
     WriteLine("Valores introducidos incorrectos");
 }