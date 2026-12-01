/*
 * Par o Impar
 * Implementa un programa que pida un número al usuario.
 * Si es par, muestra "Par".
 * Si es impar, muestra "Impar".
 * Usa % para determinar la paridad.
 */
 using static System.Console;
 
 WriteLine("Escribe un numero");
 bool inputOK = int.TryParse(ReadLine() ?? "", out int numero);
 
 string mensaje = inputOK 
    ? numero % 2 == 0
        ? "El número es par"
        : "El número es impar"
    : "Valor introducido incorrecto";
    
    WriteLine(mensaje);