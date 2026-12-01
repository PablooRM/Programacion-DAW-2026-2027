/*
Crea un archivo `ej16.cs` que defina 
`enum Rango { Bronce = 1, Plata = 2, Oro = 3, Platino = 4, Diamante = 5, Leyenda = 6 }`. 
Declara una variable, asígnale `Rango.Oro` y muestra su nombre y valor numérico.
*/

//guardo la variable como tipo Rango en vez de como tipo int haciendo (int)Rango.Oro
//si hiciese eso, tendria que hacer un casteo inverso en el WriteLine con ((rango)numRango)
//Para mostrar el nombre oro, ya que si no lo haces, solo muestra el valor 3
Rango numRango = Rango.Oro;

Console.WriteLine(numRango);
Console.WriteLine((int)numRango);

enum Rango { Bronce = 1, Plata = 2, Oro = 3, Platino = 4, Diamante = 5, Leyenda = 6 }