/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 6/5/2025
 * Hora: 14:42
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	//Ej 5 p5
	public class OrdenAulaLlena:OrdenEnAula1
	{
		private Aula aula;
		public OrdenAulaLlena( Aula A)
		{
			this.aula=A;
		}
		
		//Implemento orden en aula
		public void ejecutar()
		{
			Console.WriteLine("El aula esta llena. Ya se puede comenzar la clase...");
			this.aula.claseLista();
		}
	}
}
