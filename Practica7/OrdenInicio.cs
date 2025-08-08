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
	public class OrdenInicio:OrdenEnAula1
	{
		private Aula aula; 
		public OrdenInicio(Aula A)
		{
			this.aula=A;
		}
		
		//Implemetno Orden En aula
		public void ejecutar()
		{
			this.aula.comenzar();
		}
	}
}
