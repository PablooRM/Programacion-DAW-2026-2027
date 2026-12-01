/*
 * Ejercicio 13: Configuración de un Juego Crea un archivo ej13.cs con constantes
 * del juego: const int VIDAS_MAXIMAS = 3; const double VELOCIDAD_BASE = 1.5;
 * const string NIVEL_INICIAL = "Bosque Oscuro";. Muestra la configuración.
 * Intenta modificar VIDAS_MAXIMAS dentro del código y comenta qué error da.
 */

 const int VIDAS_MAXIMAS = 3;
 const double VELOCIDAD_BASE = 1.5;
 const string NIVEL_INICIAL = "Bosque Oscuro";

Console.WriteLine($"Tienes {VIDAS_MAXIMAS} vidas máximas.");
Console.WriteLine($"Tienes {VELOCIDAD_BASE} de velocidad base.");
Console.WriteLine($"El nivel inicial es: {NIVEL_INICIAL}.");

//VIDAS_MAXIMAS = 5;