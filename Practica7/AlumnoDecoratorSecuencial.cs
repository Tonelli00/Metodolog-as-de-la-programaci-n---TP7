/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 25/4/2025
 * Hora: 14:10
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Text;
using MetodologíasDeProgramaciónI;
namespace Practicas_MDPI
{
	/// <summary>
	/// Description of AlumnoDecoratorSecuencial.
	/// </summary>
	public class AlumnoDecoratorSecuencial:AlumnoDecorator
	{ 	
		private int valor;//Este valor es el que nos va a dar en que posicion esta.
		
		public AlumnoDecoratorSecuencial(IAlumno a,int v): base(a)
		{
			this.valor=v;
		}
//		public string mostrarCalificacion()
//		{
//			string texto = this.nombre +"	"+this.calificacion;
//			return texto;
//		}
		public override string mostrarCalificacion() 
		{
			
			//Ratón Pérez (12345/6) 6
			//1)Ratón Pérez (12345/6) 6	
			string texto=(valor)+")"+base.mostrarCalificacion();
			return texto;
			
		}
	}
}
