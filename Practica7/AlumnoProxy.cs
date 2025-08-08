/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 1/5/2025
 * Hora: 12:05
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	//EJ 1 PRACTICA 5.
	public class AlumnoProxy:IAlumno,Comparable
	{
		private IAlumno alumnoReal;
		private string nombreProxy;
		private int opcion; //Esto lo hago para que se pueda elegir si crear alumno o alumno muy estudioso
		public AlumnoProxy(string nombre,int opc)
		{
			this.nombreProxy=nombre;
			this.opcion=opc; 
		}
		//Implemento Interface IAlumno
		//Lo que el proxy puede resolver (No es necesario crear un alumno)
		public string getNombre()
		{
			return "Soy proxy: "+nombreProxy;
		}
		public void setNombre(string nombreNuevo)
		{
			this.alumnoReal.setNombre(nombreNuevo);
		}
		
		//Lo que el proxy no puede resolver (Aca se tiene que crear si o si el alumno)
		
		public int getDNI(){
			if(alumnoReal==null)
			{
					;
				alumnoReal=(Alumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo
				alumnoReal.setNombre(nombreProxy); //Una vez que se crea le agrego directamente el nombre del alumno proxy
			}
			else{return alumnoReal.getDNI();}//Si esta creado devuelvo el dni de forma automatica
				
			return alumnoReal.getDNI(); // Si es que no esta creado lo devuelvo aca.
		}
		public int getPROMEDIO(){
			if(alumnoReal==null)
			{
				alumnoReal=(Alumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo
				alumnoReal.setNombre(nombreProxy);
			}
			else{return alumnoReal.getPROMEDIO();}//Si esta creado devuelvo el promedio de forma automatica
				
			return alumnoReal.getPROMEDIO(); // Si es que no esta creado lo devuelvo aca.
		}
		public int getCALIFICACION(){
			if(alumnoReal==null)
			{
				alumnoReal=(Alumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo
				alumnoReal.setNombre(nombreProxy);
			}
			else{return alumnoReal.getCALIFICACION();}//Si esta creado devuelvo la calificacion de forma automatica
				
			return alumnoReal.getCALIFICACION(); // Si es que no esta creado lo devuelvo aca.
		}
		public int getLEGAJO(){
			if(alumnoReal==null)
			{
				alumnoReal=(Alumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo
				alumnoReal.setNombre(nombreProxy);
			}
			else{return alumnoReal.getLEGAJO();}//Si esta creado devuelvo el legajo de forma automatica
				
			return alumnoReal.getLEGAJO(); 
		}
		public void SetPolitica(PoliticaDeComp NuevaPolitica)
		{
			if(alumnoReal==null)
			{
				alumnoReal=(Alumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo
				alumnoReal.setNombre(nombreProxy);
			}
			else{alumnoReal.SetPolitica(NuevaPolitica);}//Si esta creado lo hago de forma automatica
				
			alumnoReal.SetPolitica(NuevaPolitica); 
		}
		public string mostrarCalificacion(){
		if(alumnoReal==null)
			{
				alumnoReal=(IAlumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo
				alumnoReal.setNombre(nombreProxy);
			}	
			return alumnoReal.mostrarCalificacion();
		
		}
		public void setCalificacion(int calificacion)
		{
		if(alumnoReal==null)
			{
				alumnoReal=(Alumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo
				alumnoReal.setNombre(nombreProxy);
			}
		else{alumnoReal.setCalificacion(calificacion);}//Si esta creado lo hago de forma automatica
				
			alumnoReal.setCalificacion(calificacion); 
		}
		public int responderPregunta(int pregunta){
		if(alumnoReal==null)
			{
				alumnoReal=(IAlumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo	
				alumnoReal.setNombre(nombreProxy);
				
			}

				
			return this.alumnoReal.responderPregunta(pregunta); 
		}
		public bool sosMayor(Comparable c){
		if(alumnoReal==null)
			{
				alumnoReal=(IAlumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo
				alumnoReal.setNombre(nombreProxy);
			}
				
			return alumnoReal.sosMayor(((AlumnoProxy)c).alumnoReal); 
		}
		public bool sosMenor(Comparable c)
			{
		if(alumnoReal==null)
			{
				alumnoReal=(IAlumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo
				alumnoReal.setNombre(nombreProxy);
			}	
				
			return alumnoReal.sosMenor(((IAlumno)c)); 
		}
		public bool sosIgual(Comparable c){
		if(alumnoReal==null)
			{
				alumnoReal=(IAlumno)FabricaDeComparables.crearAleatorio(opcion); //Si no esta creado el alumno. Lo creo
				alumnoReal.setNombre(nombreProxy);
			}

		return alumnoReal.sosIgual(((IAlumno)c)); //Casteadp
		}
	}
}
