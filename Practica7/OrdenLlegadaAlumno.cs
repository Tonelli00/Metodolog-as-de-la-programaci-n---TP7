/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 6/5/2025
 * Hora: 15:02
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	//Ejercicio 7 p5
	public class OrdenLlegadaAlumno:OrdenEnAula2
	{
		private Aula aula;
		public OrdenLlegadaAlumno(Aula a)
		{
			this.aula=a;
		}
		//Implemento OrdenEnAula2
		public void ejecutar(Comparable C)
		{
			this.aula.nuevoAlumno((IAlumno)C);
		}
	}
}
