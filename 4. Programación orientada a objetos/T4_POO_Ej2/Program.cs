/*
 * Ejercicio 2: Tu canal de Twitch
 * Crea la clase Canal con Nombre, Seguidores y EnDirecto (bool).
 * Implementa Emitir(bool directo) para cambiar el estado,
 * GanarSeguidores(int n)
 * que solo acepte valores positivos
 * y un ToString() con el resumen del canal.
 */
using static System.Console;
 
 Canal PabloGames = new Canal("PabloGames", 20.000, true);
 
 WriteLine(PabloGames);