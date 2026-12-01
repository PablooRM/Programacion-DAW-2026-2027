/*
Crea un archivo `ej19.cs` que pida el peso (kg) y la altura (m) al usuario. 
Calcula el IMC = peso / (altura * altura). 
Usa `double.TryParse()` para leer los datos de forma segura. 
Muestra el resultado y la clasificación (bajo peso, normal, sobrepeso, obesidad).
*/

using static System.Console;

WriteLine("Dime tu peso en kg");
string pesoInput = ReadLine() ?? "";
bool pesoInputOk = double.TryParse(pesoInput, out double peso);

WriteLine("Dime tu altura en metros y con coma");
string alturaInput = ReadLine() ?? "";
bool alturaInputOk = double.TryParse(alturaInput, out double altura);

bool datosCorrectos = pesoInputOk && alturaInputOk && peso > 0 && altura > 0;

double calcImc = datosCorrectos ? (peso / (altura * altura)) : 0;
string clasificacion = calcImc < 18.5 ? "bajo peso" : calcImc <= 24.9 ? "normal" : calcImc <= 29.9 ? "sobrepeso" : "obesidad";

WriteLine(datosCorrectos ? $"Tu peso es: {peso}\nTu altura es: {altura} metros\nTu IMC es: {calcImc:F2}\nTu clasificacion es: {clasificacion}" : "Algún dato introducido es incorrecto");


