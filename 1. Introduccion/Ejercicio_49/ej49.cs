/*
Crea un archivo ej49.cs con int nivel = 150; int oro = 5000;. 
Un jugador está en "Top 100" si `nivel > 200 && oro > 10000`. 
Expresa la condición de que NO está en Top 100 usando De Morgan: !(A && B) == !A || !B. 
Muestra ambos resultados.
*/
using static System.Console;

int nivel = 150;
int oro = 5000;

bool esTop100 = nivel > 200 && oro > 10000;

bool NoEsTop100Morgan= nivel <= 200 || oro <= 10000;

WriteLine(esTop100);
WriteLine(NoEsTop100Morgan);