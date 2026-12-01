/*
 * Media con Centinela
 * Implementa un programa con while que pida notas al usuario.
 * Cuando escriba -1 (centinela), se detiene y muestra la media de las notas válidas.
 */
 using static System.Console;
 
 double suma = 0;
 double notas = 0;
 int contador = 0;

 while (notas != -1)
 {
     WriteLine("Dime tus notas (1-10), escribe -1 para terminar");
     bool notaOk = double.TryParse(ReadLine() ?? "", out notas);

     if (notaOk && notas > 0 && notas <= 10)
     {
         suma += notas;
         contador++;
     }
     else if (notaOk && notas != -1)
     {
        WriteLine("Valores introducidos incorrectos");
     }
 }

 WriteLine($"La media de tus notas es: {suma/contador}");
 