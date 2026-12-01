/*
 * Ejercicio 12: Tu Perfil de Gamer Crea un archivo ej12.cs que genere un Guid
 * aleatorio con Guid.NewGuid() como "ID de jugador" y muestre la fecha y
 * hora actual con DateTime.Now como "Última conexión". Muestra ambos valores.
 */

 Guid id = Guid.NewGuid();
 DateTime hora = DateTime.Now;

 Console.WriteLine($"ID de jugador: {id}");
 Console.WriteLine($"Última conexión: {hora}");