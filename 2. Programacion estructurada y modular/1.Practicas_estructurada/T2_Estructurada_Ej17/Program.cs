/*
 * Mayor de Dos
 * Implementa un programa que pida dos números.
 * Usa un ternario para mostrar cuál es el mayor.
 */
 using static System.Console;
 
 WriteLine("Dime el primer número");
 bool inputOk = int.TryParse(ReadLine() ?? "", out int numeroInput1);
 
 WriteLine("Dime el segundo número");
 bool inputOk2 = int.TryParse(ReadLine() ?? "", out int numeroInput2);
 
 string mensaje = inputOk && inputOk2 
    ? numeroInput1 > numeroInput2 
        ? $"El número: {numeroInput1} es mayor que {numeroInput2}"
        : numeroInput1 < numeroInput2 
            ?$"El numero {numeroInput2} es mayor que {numeroInput1}"
            : "Los numeros son iguales"
    :"Valores introducidos incorrectos";
    
    WriteLine(mensaje);