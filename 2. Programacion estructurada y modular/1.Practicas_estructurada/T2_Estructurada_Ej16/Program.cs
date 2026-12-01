/*
 * Ternario Anidado: Nota
 * Implementa un programa que pida una nota (0-10).
 * Usa un ternario anidado para mostrar:
 * "Malo" (<4), "Regular" (4-6), "Bueno" (7-8), "Excelente" (9-10).
 */
 using static System.Console;
 
 WriteLine("Dime tu nota");
 bool inputOk = int.TryParse(ReadLine() ?? "", out int numeroInput);
 
 string mensaje = inputOk && numeroInput >= 0 && numeroInput <= 10 
    ? numeroInput < 4 
        ? "Malo"
        : numeroInput <= 6 
            ? "Regular"
            : numeroInput <= 8 
                ? "Bueno"
                : "Excelente"
    
    :"La nota debe estar comprendida entre 0 y 10";
    
    WriteLine(mensaje);