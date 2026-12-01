/*
 * Multiplicar por sumas
 * Implementa un programa que pida dos números enteros positivos.
 * Usa un while para multiplicar por restas sucesivas
 * (ej: 3 × 4 = 3+3+3+3). Muestra el resultado.
 */
 using static System.Console;
 
 WriteLine("Dime el primer número");
 bool inputOk = int.TryParse(ReadLine() ?? "", out int num1);

 WriteLine("Dime el segundo número");
 bool inputOk2 = int.TryParse(ReadLine() ?? "", out int num2);
 
 int contador = 0;
 int suma = 0;

 if (inputOk && inputOk2 && num1 > 0 && num2 > 0)
 {
     while (contador < num2)
     {
         suma += num1;
         contador++;
     }
     WriteLine($"El resultado es: {suma}");
 }
 else
 {
     WriteLine("Valores introducidos incorrectos");
 }