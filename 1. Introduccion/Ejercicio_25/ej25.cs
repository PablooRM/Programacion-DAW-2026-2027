/*
Ejercicio 25: Estadísticas de un Streamer Crea un archivo ej25.cs 
con var seguidoresTwitch = 150000; var seguidoresYouTube = 850000; var ratio = (double)seguidoresYouTube / seguidoresTwitch;. 
Calcula y muestra la suma de seguidores y el ratio entre plataformas.
*/

using static System.Console;

var seguidoresTwitch = 150000;
var seguidoresYoutube = 850000;
var ratio = (double)seguidoresYoutube / seguidoresTwitch;

var seguidoresTotales=seguidoresTwitch+seguidoresYoutube;

WriteLine($"El número total de seguidores totales entre las 2 plataformas es: {seguidoresTotales}");
WriteLine($"Youtube tiene {ratio:F2} veces los seguidores de Twitch");