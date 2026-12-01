/*
Crea un archivo `ej45.cs` con `string? mensajeError = null;`. 
Usa `?? "Sin errores"` para mostrar un mensaje por defecto. 
Luego prueba con `mensajeError = "Archivo no encontrado"` 
y muestra el mensaje real.
*/
using static System.Console;

string? mensajeError = null;
string sinErrores = mensajeError ?? "Sin errores";

WriteLine(sinErrores);

mensajeError = "Archivo no encontrado";

WriteLine(mensajeError);

