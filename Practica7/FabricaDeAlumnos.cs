/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 5/4/2025
 * Hora: 18:20
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	public class FabricaDeAlumnos:FabricaDeComparables
	{
		//EJ 5 practica 3
		//ESTA SI ES LA FABRICA QUE CREA UN COMPARABLE. EN ESTE CASO, ALUMNOS.
		//En todo el sist este es el unico lugar dodne se tiene que encontrar los NEW alumno.
	
		public FabricaDeAlumnos()
		{
			this.GeneradorDeCadenaDeResponsables(); // Lo hago en el constructor porque asi ya estoy seguro de que hay una instancia de fabrica de alumnos 
		}
		public override Comparable crearAleatorio() //Ahora sabe crear un alumno de forma aleatoria
		{
			return new Alumno(responsable.stringAleatorio(),responsable.numeroAleatorio(10000000),responsable.numeroAleatorio(10000),responsable.numeroAleatorio(10));
		}
		
		public override Comparable crearPorTeclado() //Ahora sabe crear un alumno por teclado.
		{
			return new Alumno(responsable.stringPorTeclado(),responsable.numeroPorTeclado(),responsable.numeroPorTeclado(),responsable.numeroPorTeclado());
		}
		public override Comparable crearDesdeArchivo()
		{
			return new Alumno(responsable.stringDesdeArchivo(5),(int)responsable.numeroDesdeArchivo(10000000),(int)responsable.numeroDesdeArchivo(10000),(int)responsable.numeroDesdeArchivo(10));
		}
	}
}
