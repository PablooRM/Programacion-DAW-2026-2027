/*
Ejercicio 30: Inversión en Criptomonedas Crea un archivo ej30.cs 
con const double COMISION = 0.01; (1%). 
Pide el monto en euros y calcula cuántos bitcoins recibes a 50000€/BTC, descontando la comisión. 
Muestra: "Inviertes {monto}€ → recibes {bitcoins} BTC (comisión: {comision}€)".
*/
using static System.Console;

const double COMISION = 0.01;

WriteLine("Dime una cantidad de euros");
bool eurosInputOk = decimal.TryParse(ReadLine() ?? "", out decimal monto);

decimal comision = monto*(decimal)COMISION;
decimal montoInvertido = monto-comision;
decimal bitcoins = montoInvertido/50000;



WriteLine($"Inviertes {monto}€ → recibes {bitcoins} BTC (comisión: {comision}€)");

