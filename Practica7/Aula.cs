/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 6/5/2025
 * Hora: 13:45
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using MetodologíasDeProgramaciónI;
namespace Practicas_MDPI
{
	//Ejercicio 3 practica 5
	public class Aula
	{
		private Teacher Teacher;
		public Aula(Teacher t)
		{
			this.Teacher=t;
		}
		public void comenzar()
		{
			Console.WriteLine("Llego el profesor");
			Teacher= new Teacher();
		}
		public void nuevoAlumno(IAlumno nuevoAlumno)
		{
			Student student = new AlumnoAdapter(nuevoAlumno);
			Teacher.goToClass(student);
		}
		public void claseLista()
		{
			Teacher.teachingAClass();
		}
		
	}
}
