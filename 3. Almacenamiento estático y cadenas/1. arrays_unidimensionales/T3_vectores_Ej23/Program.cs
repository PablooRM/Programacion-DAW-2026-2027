/*
 * ¿Dónde está la Mosca?
 * Implementa el juego de la mosca con un array de 20 casillas (índices 0-19).
 * La mosca está oculta en una posición aleatoria.
 * Al arrancar, el programa pregunta al jugador cuántos intentos quiere (si deja la entrada vacía, se usan 5)
 * y valida que sea un número entero mayor que 0.
 * El jugador introduce una posición y el programa responde:
 * "¡Tocada!" si acierta, "¡Casi! La mosca revolotea" si está en una casilla adyacente (la casilla ±1),
 * o "Agua" si está lejos.
 * Cuando la mosca revolotea se va a otra casilla aleatoria del tablero, no necesariamente a la de al lado.
 * Ejemplo de partida:
+

=== ¿Dónde está la mosca? (0-19) ===
Tu tiro: 5 → Agua
Tu tiro: 10 → ¡Casi! La mosca revolotea
Tu tiro: 11 → ¡Tocada! Has dado en la mosca en 3 intentos
 */
 using static System.Console;
 
 Random rnd = new Random();
 int[] posiciones = new int[20];
 int posicionMosca = rnd.Next(0,20);
 int numeroIntentos = 5;
 bool inputOK = false;
 
 WriteLine(posicionMosca);

 PedirNumeros();
 ValidarNumeros();

 void PedirNumeros()
 {

  do
  {
   WriteLine("¿Cuántos intentos quieres realizar?");
      if (inputOK = int.TryParse(ReadLine() ?? "", out int numeroInput))
      {
          WriteLine($"Has seleccionado {numeroInput} intentos");
            numeroIntentos = numeroInput;
      }
      else
      { 
          WriteLine("Valores introducidos incorrectos");
      }
       
  }while (!inputOK);
 }

 void ValidarNumeros()
 {
     if (!inputOK || numeroIntentos < 1)
     {
         WriteLine("Introduce un valor mayor de 1");
     }
 }
 