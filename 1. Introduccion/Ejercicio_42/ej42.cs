/*
Ejercicio 42: Expresión Lógica Compleja 
Crea un archivo ej42.cs que evalúe !(true && false) || (true || false). 
Descompón la expresión paso a paso en comentarios y 
muestra el resultado final.
*/
using static System.Console;

bool pruebaOperadores = !(true && false) || (true || false);

WriteLine(pruebaOperadores);

//orden de prioridad operadores ()  -->  !  -->  &&  --> ||

// reglas de &&: si las 2 son true = true. Si hay algún false = false.
// reglas de ||: si las 2 son false = false. Si hay algún true = true.

/*
1º Se evalua el primer parentesis: (true && false) --> false.
2º Se evalua el segundo parentesis: (true || false) --> true.
3º Como el ! tiene prioridad se evalua el primer parentesis !(false) = true.
4º Nos queda true || true = true.
5º Resultado: true 
*/