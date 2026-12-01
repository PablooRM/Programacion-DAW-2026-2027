/*
Crea un archivo `ej17.cs` que defina 
`enum EstadoPartida { Esperando, EnCurso, Pausada, Finalizada, Cancelada }`. 
Declara una variable, asígnale `EstadoPartida.EnCurso` y muestra el estado.
*/
using static System.Console;

EstadoPartida miPartida = EstadoPartida.EnCurso;

WriteLine(miPartida);

enum EstadoPartida { Esperando, EnCurso, Pausada, Finalizada, Cancelada }