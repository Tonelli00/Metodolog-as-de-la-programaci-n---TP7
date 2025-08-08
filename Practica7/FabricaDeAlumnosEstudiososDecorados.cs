/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 9/5/2025
 * Hora: 17:24
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	/// <summary>
	/// Description of FabricaDeAlumnosEstudiososDecorados.
	/// </summary>
	public class FabricaDeAlumnosEstudiososDecorados:FabricaDeComparables
	{
		public FabricaDeAlumnosEstudiososDecorados()
		{
			this.GeneradorDeCadenaDeResponsables();
		}
		public override Comparable crearAleatorio() //Ahora sabe crear un alumno de forma aleatoria
		{
			IAlumno Alumno_Decorado =  new AlumnoMuyEstudioso(responsable.stringAleatorio(),responsable.numeroAleatorio(10000000),responsable.numeroAleatorio(10000),responsable.numeroAleatorio(10));
			Alumno_Decorado=new AlumnoDecoratorXLegajo(Alumno_Decorado);
			Alumno_Decorado=new AlumnoDecoratorXNota(Alumno_Decorado);
			Alumno_Decorado=new AlumnoDecoratorXCondicion(Alumno_Decorado);
			Alumno_Decorado=new AlumnoDecoratorRecuadro(Alumno_Decorado);
			return Alumno_Decorado;
		}
		public override Comparable crearPorTeclado() //Ahora sabe crear un alumno por teclado.
		{
			IAlumno Alumno_Decorado= new AlumnoMuyEstudioso(responsable.stringPorTeclado(),responsable.numeroPorTeclado(),responsable.numeroPorTeclado(),responsable.numeroPorTeclado());
			Alumno_Decorado=new AlumnoDecoratorXLegajo(Alumno_Decorado);
			Alumno_Decorado=new AlumnoDecoratorXNota(Alumno_Decorado);
			Alumno_Decorado=new AlumnoDecoratorXCondicion(Alumno_Decorado);
			Alumno_Decorado=new AlumnoDecoratorRecuadro(Alumno_Decorado);
			return Alumno_Decorado;
		}
		public override Comparable crearDesdeArchivo()
		{
			return new AlumnoMuyEstudioso(responsable.stringDesdeArchivo(5),(int)responsable.numeroDesdeArchivo(10000000),(int)responsable.numeroDesdeArchivo(10000),(int)responsable.numeroDesdeArchivo(10));
		}
	}
}
