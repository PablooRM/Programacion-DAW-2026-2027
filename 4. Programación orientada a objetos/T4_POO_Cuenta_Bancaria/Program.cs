using T4_POO_Cuenta_Bancaria.Models;
using static System.Console;

Cuenta cuenta1 = new Cuenta("Pablo García", "12345678A");
Cuenta cuenta2 = new Cuenta("Pepe Pérez", "12345678B");

WriteLine("=== Datos de la cuenta ===");
WriteLine(cuenta1);
WriteLine("");
WriteLine("-------------------------");
WriteLine("");
WriteLine(cuenta2);

WriteLine("\n=== Ingresos ===");

cuenta1.Ingresar(100);
cuenta1.Ingresar(-50);
cuenta1.Ingresar(0);

WriteLine(cuenta1);

WriteLine("\n=== Retiradas ===");

cuenta1.Retirar(200);
cuenta1.Retirar(1000);
cuenta1.Retirar(-20);

WriteLine(cuenta1);

WriteLine("\n=== Bloquear cuenta ===");

cuenta1.BloquearCuenta();
WriteLine(cuenta1);
cuenta1.Ingresar(100);
cuenta1.Retirar(50);

WriteLine("\n=== Desbloquear cuenta ===");

cuenta1.DesbloquearCuenta();
WriteLine(cuenta1);

WriteLine("\n=== Comparar cuentas ===");

WriteLine($"¿Son iguales? {cuenta1.SonIguales(cuenta2)}");

WriteLine("\n=== DATOS FINALES ===");
WriteLine(cuenta1);
WriteLine(cuenta2);