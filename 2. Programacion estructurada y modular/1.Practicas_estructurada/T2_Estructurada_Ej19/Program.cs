/*
 * Tipo de Sangre
 * Implementa un programa que pida un número (1-4).
 * Usa switch: 1=A+, 2=A-, 3=B+, 4=O+. Default → "Desconocido".
 */
 using static System.Console;
 
 WriteLine("Dime un numero (1-4)");
 int.TryParse(ReadLine() ?? "", out int numeroInput);
 
     string grupoSanguineo = "";

     switch (numeroInput)
     {
         case 1:
             grupoSanguineo = "A+";
             break;
         case 2:
             grupoSanguineo = "A-";
             break;
         case 3:
             grupoSanguineo = "B+";
             break;
         case 4:
             grupoSanguineo = "O+";
             break;
         default:
             grupoSanguineo = "Desconocido";
             break;
     }
 
     WriteLine($"El grupo sanguineo es: {grupoSanguineo}");
