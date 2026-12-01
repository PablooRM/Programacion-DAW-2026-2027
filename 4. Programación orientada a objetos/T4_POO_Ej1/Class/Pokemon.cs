/*
 * Ejercicio 1: Ficha de tu Pokémon
 * Crea la clase Pokemon con las propiedades Nombre, Nivel y Tipo,
 * usando un enum TipoPokemon { Fuego, Agua, Planta, Electrico, Normal }.
 * Añade un constructor y sobrescribe ToString() para que
 * la ficha se muestre como Pikachu [Electrico] Nv. 12.
 */

using T4_POO_Ej1.Enum;
namespace T4_POO_Ej1.Class;

public class Pokemon
{
    public string Nombre { get; set; }
    public int Nivel { get; set; }
    public TipoPokemon Tipo { get; set; }
    

    public Pokemon(string nombre, int nivel, TipoPokemon tipo)
    {
        Nombre = nombre;
        Nivel = nivel;
        Tipo = tipo;
    }
    
    public override string ToString() {
        return $"{Nombre} [{Tipo}] Nv. {Nivel}";
    }
}