/*
 * Ejercicio 15: Tipos de Pokémon Crea un archivo ej15.cs que defina una
 * enumeración TipoPokemon { Fuego, Agua, Planta, Electrico, Normal }.
 * Declara una variable de tipo TipoPokemon, asígnale TipoPokemon.Electrico y muéstrala.
 */

TipoPokemon miPokemon = TipoPokemon.Electrico;

Console.WriteLine($"El pokemon elegido es de tipo: {miPokemon}");

enum TipoPokemon {Fuego,Agua,Planta,Electrico,Normal}