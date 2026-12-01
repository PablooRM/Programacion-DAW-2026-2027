/*
 Ejercicio 7: Estadísticas de un Videojuego: 
 Crea un archivo ej07.cs. 
 En tu juego favorito tienes: 
 nivel (int, 42), 
 experiencia (long, 1250000), 
 vida (double, 85.5), 
 nombrePersonaje (string, "Shadow"). 
 
 Usa var para declarar las variables y muestra el tipo inferido con GetType().Name junto al valor.
 */
 
 var nivel = 42;
 var experiencia = 1250000L;
 var vida = 85.5;
 var nombrePersonaje = "Shadow";
 
 Console.WriteLine($"La variable nivel contiene el valor: {nivel} - Tipo inferido: {nivel.GetType().Name}");
 Console.WriteLine($"La variable experiencia contiene el valor: {experiencia} - Tipo inferido: {experiencia.GetType().Name}");
 Console.WriteLine($"La variable vida contiene el valor: {vida} - Tipo inferido: {vida.GetType().Name}");
 Console.WriteLine($"La variable Nombre personaje contiene el valor: {nombrePersonaje} - Tipo inferido: {nombrePersonaje.GetType().Name}");