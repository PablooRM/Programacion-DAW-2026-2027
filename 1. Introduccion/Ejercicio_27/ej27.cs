/*
Ejercicio 27: Precedencia en un Videojuego Crea un archivo ej27.cs. 
En un juego, el daño se calcula: 
dañoBase * multiplicador - defensa / 2. 
Declara dañoBase = 100, multiplicador = 2, defensa = 20;. 
Calcula el daño final y explique por qué * y / se ejecutan antes que -.
*/

int dañoBase = 100;
int multiplicador = 2;
int defensa = 20;

int dañoFinal= dañoBase * multiplicador - defensa / 2;

Console.WriteLine(dañoFinal);

// * y / tienen prioridad sobre + y -, por eso se ejecutan antes.