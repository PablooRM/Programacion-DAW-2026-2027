/*
Ejercicio 22: Temperature Check para eSports Crea un archivo ej22.cs que pida la temperatura del servidor (decimal). 
Si es < 30, muestra "Servidor OK". Si es >= 30 y < 50, muestra "Advertencia: temperatura alta". 
Si es >= 50, muestra "CRÍTICO: servidor sobrecalentado".
*/
using static System.Console;

WriteLine("Introduce la temperatura del servidor");
bool temperaturaInputOk=decimal.TryParse(ReadLine() ?? "", out decimal temperaturaInput);

// condición1 ? (condición2 ? resultado2 : condición3 ? resultado3 : resultado4) : resultado1
string estadoServidor = temperaturaInputOk ? (temperaturaInput <30 ? "Servidor OK": temperaturaInput >= 30 && temperaturaInput <50 ? "Advertencia: Temperatura alta" : "CRÍTICO: servidor sobrecalentado"):"Datos erroneos"; 
  
WriteLine(estadoServidor);