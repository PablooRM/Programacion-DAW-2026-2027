/*
 *Paso por Valor
 * Implementa un procedimiento void IntentarDoblar(int n)
 * que multiplique n por 2 y lo muestre por pantalla.
 * Llámalo con el valor 5 y comprueba en el programa principal que la variable original no ha cambiado.
 * Comenta por qué ocurre y cómo lo arreglaría el modificador ref (recuerda el Ejercicio 12).
 */
using static System.Console;

int valorOriginal = 5;

WriteLine(valorOriginal);
IntentarDoblar(valorOriginal);
WriteLine(valorOriginal);


void IntentarDoblar(int n){
   int doble = n * 2;
   WriteLine(doble);
}
 //porque el argumento valorOriginal pasa por valor al parametro n al llamar al procedimiento
 //y le pasamos una copia, no el original, para editar el original habria que pasarlo por referencia