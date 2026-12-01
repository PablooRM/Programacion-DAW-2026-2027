/*
 * Ejercicio 2: Tu canal de Twitch
 * Crea la clase Canal con Nombre, Seguidores y EnDirecto (bool).
 * Implementa Emitir(bool directo) para cambiar el estado,
 * GanarSeguidores(int n)
 * que solo acepte valores positivos
 * y un ToString() con el resumen del canal.
 */

namespace T4_POO_Ej2.class;

public class Canal
{
    public string Nombre { get; set;}
    public int Seguidores { get; set;}
    public bool EnDirecto { get; set;}

    public Canal(string nombre, int seguidoresNuevos, bool enDirecto)
    {
        Nombre = nombre;
        Seguidores = seguidoresNuevos;
        EnDirecto = enDirecto;
    }

    public override string ToString()
    {
        return $"El canal de {Nombre} {EnDirecto} en directo  y ha ganado {Seguidores} seguidores";
    }

    public bool Emitir(bool directo)
    {
        return directo == true ? "Está" : "No está";
    }

    public int GanarSeguidores(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentOutOfRangeException();
        }
    }
    
}