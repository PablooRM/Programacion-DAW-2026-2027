/*
 * Día de la Semana
 * Implementa un programa que pida un número del 1 al 7.
 * Usa switch para mostrar el día de la semana.
 * Si es 6 o 7, muestra "¡Fin de semana!".
 * Usa case 6: case 7: para agrupar.
 */
 using static System.Console;
 
 WriteLine("Dime un numero (1-7)");

 string diaSemana = "";

 if (int.TryParse(ReadLine() ?? "", out int numeroInput) && numeroInput >= 1 && numeroInput <= 7)
 {
     switch (numeroInput)
     {
         case 1:
             diaSemana = "Lunes";
             break;
         case 2:
             diaSemana = "Martes";
             break;
         case 3:
             diaSemana = "Miércoles";
             break;
         case 4:
             diaSemana = "Jueves";
             break;
         case 5:
             diaSemana = "Viernes";
             break;
         case 6: 
         case 7:
             diaSemana = "¡Fin de semana!";
             break;
     }
     WriteLine($"Hoy es: {diaSemana}");
 }
 else
 {
     WriteLine("Opción inválida");
 }