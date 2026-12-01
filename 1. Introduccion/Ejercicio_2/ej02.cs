/*
Ejercicio 2: Perfil de TikTok Crea un archivo ej02.cs que 
declare variables con tu información de perfil: 
nombre de usuario (string), seguidores (int), videosPublicados (int), 
esVerificado (bool). Muestra todo con interpolación. 
Luego calcula y muestra los seguidores por video publicado.
*/

String nombreDeUsuario = "Pablo";
int seguidores = 800;
int videosPublicados = 20;
bool esVerificado= true;

Console.WriteLine($"Mi nombre de usuario es {nombreDeUsuario}");
Console.WriteLine($"Tengo {seguidores} seguidores");
Console.WriteLine($"He publicado {videosPublicados} videos");
Console.WriteLine($"¿Estoy verificado? {esVerificado}");
Console.WriteLine($"Mis seguidores por video publicado son: {seguidores/videosPublicados}");
