/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 17/4/2025
 * Hora: 19:06
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	/// <summary>
	/// Description of IAlumno.
	/// </summary>
	public interface IAlumno:Comparable
	{
		string getNombre();
		void setNombre(string nombreNuevo);
		int getDNI();
		int getPROMEDIO();
		int getCALIFICACION();
		int getLEGAJO();
		void SetPolitica(PoliticaDeComp NuevaPolitica);
		string mostrarCalificacion();
      	void setCalificacion(int calificacion);
        int responderPregunta(int pregunta);
 
		
		
	}
}
