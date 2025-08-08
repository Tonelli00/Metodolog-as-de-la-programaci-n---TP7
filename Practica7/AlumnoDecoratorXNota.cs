/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 19/4/2025
 * Hora: 16:27
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	/// <summary>
	/// Description of AlumnoDecoratorXNota.
	/// </summary>
	public class AlumnoDecoratorXNota:AlumnoDecorator
	{
		public AlumnoDecoratorXNota(IAlumno alumno):base(alumno)
		{
		}
		public override string mostrarCalificacion()
		{
			string texto=""; 
			switch (this.getCALIFICACION())
			{
				case 0:
					texto=base.mostrarCalificacion()+"	"+"(CERO)";
					break;
				case 1:
					texto=base.mostrarCalificacion()+"	"+"(UNO)";
					break;
				case 2:
					texto=base.mostrarCalificacion()+"	"+"(DOS)";
					break;
				case 3:
					texto=base.mostrarCalificacion()+"	"+"(TRES)";
					break;
				case 4:
					texto=base.mostrarCalificacion()+"	"+"(CUATRO)";
					break;
				case 5:
					texto=base.mostrarCalificacion()+"	"+"(CINCO)";
					break;
				case 6:
					texto=base.mostrarCalificacion()+"	"+"(SEIS)";
					break;
				case 7:	
					texto=base.mostrarCalificacion()+"	"+"(SIETE)";
					break;
				case 8:
					texto=base.mostrarCalificacion()+"	"+"(OCHO)";
					break;
				case 9:
					texto=base.mostrarCalificacion()+"	"+"(NUEVE)";
					break;
				case 10:
					texto=base.mostrarCalificacion()+"	"+"(DIEZ)";
					break;
			}
			return texto;
		}
	}
}
