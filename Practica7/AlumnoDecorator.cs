/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 19/4/2025
 * Hora: 16:03
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	/// <summary>
	/// Description of AlumnoDecorator.
	/// </summary>
	public abstract class AlumnoDecorator:IAlumno
	{
		private IAlumno alumno;
		public AlumnoDecorator(IAlumno a)
		{
			this.alumno = a ;
		}
		//Implemento IAlumno 
		public  string getNombre(){
			return this.alumno.getNombre();
		}
		public void setNombre(string nombreNuevo)
		{
			this.alumno.setNombre(nombreNuevo);
		}
		
		public  int getDNI(){
			return this.alumno.getDNI();
		}
		public  int getPROMEDIO(){
			return this.alumno.getPROMEDIO();
		}
		public  int getCALIFICACION(){
			return this.alumno.getCALIFICACION();
		}
		public  int getLEGAJO()
		{
			return this.alumno.getLEGAJO();
		}
		public void setCalificacion(int calificacion)
		{
			this.alumno.setCalificacion(calificacion);
		}
		public int responderPregunta(int pregunta)
		{
			return this.alumno.responderPregunta(pregunta);
		}
		public void SetPolitica(PoliticaDeComp NuevaPolitica)
		{
			this.alumno.SetPolitica(NuevaPolitica);
		}
		
		public virtual string mostrarCalificacion()
		{
			return this.alumno.mostrarCalificacion();
		}
		
		public bool sosMayor(Comparable c)
		{
			return alumno.sosMayor(((IAlumno)c)); //Si yo dejo todo casteado con IAlumno puedo comparar alumnos proxys con alumnos decorados.Alumno proxy tambien esta casteado
			//Con IAlumno en los metodos de de comparacion
		}
		
		public  bool sosMenor(Comparable c)
		{
			return alumno.sosMenor(((IAlumno)c));
		}
		
		public  bool sosIgual(Comparable c)
		{
			return alumno.sosIgual(((IAlumno)c));
		}
		
	
	}
}
