/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 10/5/2025
 * Hora: 17:50
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;

namespace Practicas_MDPI
{
	/// <summary>
	/// Description of AlumnoCompuesto.
	/// </summary>
	public class AlumnoCompuesto:IAlumno,Comparable
	{
		private List<IAlumno> hijos=new List<IAlumno>();//Creo una lista porque puede tener muchos alumnos.
		public AlumnoCompuesto() 
		{
			this.hijos= new List<IAlumno>();
		}
		//Metodos fundamentales de las listas
		
		public void agregarAlumno(IAlumno a)
		{
			hijos.Add(a);
		}
		public void sacarAlumno(int indice)
		{
			hijos.Remove(hijos[indice]); 
		}
		public int totalAlumnos()
		{
			return hijos.Count;
		}
		public bool existeIAlumno(IAlumno a)
		{
			foreach(IAlumno alumno in hijos)
			{
				if(alumno.sosIgual(a))
				{
					return true;
					
				}
				
			}
			return false;
		}
		public IAlumno obtenerIAlumno(int indice)
		{
			return (IAlumno)hijos[indice];
		}
		
		//Fin de los metodos fundamentales de las listas. 
		
		//Implemento interface IAlumno
		public string getNombre(){
			string todosLosAlumnos="";
			foreach(IAlumno alum in hijos)
			{
				todosLosAlumnos+=alum.getNombre()+"\n"; //Aca lo que se hace es que se recorre toda la lista de alumnos que tenga este compuesto y le saca el nombre a todos.
													//En caso de que uno de los alumnos que tenga aca sea tambien compuesto, va a volver a llamar a este metodo y me va a devolver el nombre de sus hijos
			}
			return todosLosAlumnos;
		}
		
		//los funcionamientos de aca en adelante son parecidos.
		
		public void setNombre(string nombreNuevo){
			foreach(IAlumno alum in hijos)
			{
				alum.setNombre(nombreNuevo);
			}
		 
		}
		public int getDNI(){
			int Dni_Mayor=0;
			foreach(IAlumno alum in hijos) //Como el ejercicio no me pide que haga cosas con este metodo. Lo que voy a hacer es que me devuelva el dni mas grande.
			{
				if(alum.getDNI()>Dni_Mayor)
				{
					Dni_Mayor=alum.getDNI();
				}
			}
			return Dni_Mayor;
		}
		public int getPROMEDIO(){ //Lo mismo aca.
			int promedio_Max=0;
			foreach(IAlumno alum in hijos)
			{
				if(alum.getPROMEDIO()>promedio_Max)
				{
					promedio_Max=alum.getPROMEDIO();
				}
			}
			return promedio_Max;
		}
		public int getCALIFICACION(){ //Aca saco un promedio.
			int suma=0;
			foreach(IAlumno alum in hijos)
			{
				suma=alum.getCALIFICACION()+suma;
			}
			return suma/totalAlumnos();
		}
		public int getLEGAJO(){ // Lo mismo aca.
			int legajo_Max=0;
			foreach(IAlumno alum in hijos)
			{
				if(alum.getLEGAJO()>legajo_Max)
				{
					legajo_Max=alum.getLEGAJO();
				}
			}
			return legajo_Max;
		}
		public void SetPolitica(PoliticaDeComp NuevaPolitica){
			foreach(IAlumno alum in hijos)
			{
				alum.SetPolitica(NuevaPolitica);
			}
		}
		public string mostrarCalificacion(){
			string mensaje = "Calificaciones del alumno compuesto:"+"\n";
			string calificaciones_Alumnos = "";
			foreach(IAlumno alum in hijos)
			{
				calificaciones_Alumnos+=alum.mostrarCalificacion()+"\n";
			}
			return mensaje+calificaciones_Alumnos;
		}
		public void setCalificacion(int calificacion){
			foreach(IAlumno alum in hijos)
			{
				alum.setCalificacion(calificacion);
			}
		}
		public int responderPregunta(int pregunta){
			int respuesta1=0;
			int respuesta2=0;
			int respuesta3=0;
			List <int> empates = new List<int>();
			foreach(IAlumno alum in hijos)
			{	int rta = alum.responderPregunta(pregunta);
				
				if(rta==1)
				{respuesta1++;}
				else if(rta==2)
				{respuesta2++;}
				else if(rta==3)
				{respuesta3++;}
			}
			
			if(respuesta1>respuesta2 && respuesta1>respuesta3)
			{return respuesta1;}
			
			 if(respuesta2>respuesta1 && respuesta2>respuesta3)
			{return respuesta2;}
			
			 if(respuesta3>respuesta1 && respuesta3>respuesta2)
			{return respuesta3;}
			
			 if(respuesta1==respuesta2 && respuesta1==respuesta3)
			{empates.Add(1);empates.Add(2);empates.Add(3);}
			
			 if(respuesta1==respuesta2)
			{empates.Add(1);empates.Add(2);}
			
			 if(respuesta1==respuesta3)
			{empates.Add(1); empates.Add(3);}
			
			 if(respuesta2==respuesta3)
			{empates.Add(2); empates.Add(3);}
			
			Random rnd = new Random();
			return empates[rnd.Next(empates.Count)];
			
		}
		
		//Metodos de comparable
		public bool sosMayor(Comparable c){
			bool bandera=false;
			foreach(IAlumno alum in hijos)
			{
				bandera = alum.sosMayor((IAlumno)c);
				break;
			}
			return bandera;
		
		}
		public bool sosMenor(Comparable c){
			bool bandera=false;
			foreach(IAlumno alum in hijos)
			{
				bandera = alum.sosMenor((IAlumno)c);
				break;
			}
			return bandera;
		}
		public bool sosIgual(Comparable c){
			bool bandera=false ;
			foreach(IAlumno alum in hijos)
			{
				bandera = alum.sosIgual((IAlumno)c);
				break; //Si encuentra 1 que sea igual. Corta la ejecucion.
			}
			return bandera;
		}
 
		
	}
}
