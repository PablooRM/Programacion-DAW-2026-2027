/*
 * Tu Setup de Programador
 * Implementa un programa que muestre tu setup de programador:
 * marca del portátil (string), pulgadas de pantalla (int), RAM en GB (int), sistema operativo (string).
 * Muestra todo con interpolación en un formato bonito.
 */
 using static System.Console;
 
 string marcaPortatil = "Acer";
 int pulgadas = 27;
 int ram = 16;
 string sistemaOperativo= "Windows 11";
 
 WriteLine($"La marca de mi portatil es: {marcaPortatil}\nMi pantalla tiene: {pulgadas} pulgadas\nTambién tiene {ram} GB de RAM\nY el SO es: {sistemaOperativo}");