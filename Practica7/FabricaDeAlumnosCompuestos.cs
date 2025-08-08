/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 15/5/2025
 * Hora: 20:01
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{

	public class FabricaDeAlumnosCompuestos:FabricaDeComparables
	{
		public FabricaDeAlumnosCompuestos()
		{
			this.GeneradorDeCadenaDeResponsables();
		}
		public override Comparable crearAleatorio() //Ahora sabe crear un alumno de forma aleatoria
		{
			AlumnoCompuesto compuesto=new AlumnoCompuesto();// Creo el alumno compuesto vacio (Este alumno es el que va a devolver la fabrica )
			for(int j=0;j<5;j++)
			{
			IAlumno alum2=(IAlumno)FabricaDeComparables.crearAleatorio(7); //Creo un alumno proxy.
			compuesto.agregarAlumno(alum2);//Agrego al alumno proxy a la lista de alumnos compuestos.
			}
			return compuesto; //Crea un alumno compuesto con 5 proxys adentro.
		}
		
		public override Comparable crearPorTeclado() //Ahora sabe crear un alumno por teclado.
		{
			return new AlumnoCompuesto();
		}
		public override Comparable crearDesdeArchivo()
		{
			AlumnoCompuesto compuesto=new AlumnoCompuesto();// Creo el alumno compuesto vacio (Este alumno es el que va a devolver la fabrica )
			for(int j=0;j<5;j++)
			{
			IAlumno alum2=(IAlumno)FabricaDeComparables.crearDesdeArchivo(5); //Creo un alumno pero leido desde archivo.
			compuesto.agregarAlumno(alum2);//Agrego al alumno 
			}
			return compuesto; //Crea un alumno compuesto con 5 alumnos adentro.
		}
	}
}
