/*
 * Saludo por Horario
 * Implementa un programa que pida la hora actual (int, 0-23).
 * Si es < 12, muestra "Buenos días".
 * Si es >= 12 y < 20, muestra "Buenas tardes".
 * Si es >= 20, muestra "Buenas noches".
 */
using static System.Console;

WriteLine("Dime que hora es (0-23)");
bool inputOk = int.TryParse(ReadLine() ?? "", out int hora);

string mensaje = hora >= 0 && hora <= 23 && inputOk
    ? hora < 12
        ? "Buenos días"
        : hora >= 12 && hora < 20
            ? "Buenas tardes"
            : "Buenas noches"
    : "Hora incorrecta";

WriteLine(mensaje);
 
 