/*
Crea un archivo `ej43.cs` con `string? avatar = null;`. 
Si el usuario no tiene avatar asignado, usa `?? "avatar_predeterminado.png"` 
para asignar uno por defecto. Muestra el resultado.
*/
using static System.Console;

string? avatar = null;
string avatarControlado = avatar ?? "avatar_predeterminado.png";

WriteLine(avatarControlado);