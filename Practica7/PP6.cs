/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 28/3/2025
 * Hora: 12:13
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections;
using MetodologíasDeProgramaciónI;
namespace Practicas_MDPI
	
{
	class Program
	{
		//Composite y template method
		public static void Main(string[] args)
		{
			
			
//			//Ej 10 p5
			Teacher teacher = new Teacher();
			Aula aula1=new Aula(teacher);
			Pila pila1 = new Pila();
			
			pila1.setOrdenInicio(new OrdenInicio(aula1));
			pila1.setOrdenAulaLlena(new OrdenAulaLlena(aula1));
			pila1.setOrdenLlegaAlumno(new OrdenLlegadaAlumno(aula1));	
			
			llenar(pila1,5);//Opcion 5 porque es la opcion de alumno decorado. Ademas, se crean 5 alumnos proxy.
			llenar(pila1,6);//Opcion 6 porque son alumnos estudiosos
			//Fin Ej 10 p5.
			
			//Ej 2 p6
			
			//darClases();
			
			//Ej 2 p6			
			
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
			
		public static void llenar(Coleccionable C,int opcion)
		{
			for(int i=0;i<20;i++)
			{	
				if(opcion == 5 && i==0) //Lo hago cuando se elija la opcion 5 porque yo se que voy a elegir crear alumnos decorados. De esta forma solo creo un solo alumno compuesto.
				{
					AlumnoCompuesto compuesto = (AlumnoCompuesto)FabricaDeComparables.crearAleatorio(8);
					for(int j = 0 ; j<5 ; j++)
					{
						IAlumno alumno1=(AlumnoProxy)FabricaDeComparables.crearAleatorio(7); //Creo 5 alumnos proxy.De esta forma tengo solamente 5 proxys que vienen del compuesto.
						compuesto.agregarAlumno(alumno1);
					}
					C.agregar(compuesto); //Agrego el compuesto al coleccionable.
				}
				Comparable elemento = FabricaDeComparables.crearAleatorio(opcion);
				C.agregar(elemento);
			}
		}
		
		//Modifico esta funcion. (Ejercicio 2 de la practica 5)
		public static void darClases()
		{

			Teacher teacher = new Teacher();	
			
			for(int i = 1 ; i<=10 ; i++)
			{
				if(i==1) //Lo pongo igual a 1 para que el primero que se cree sea un alumno compuesto.
				{
					IAlumno compuesto = (IAlumno)FabricaDeComparables.crearAleatorio(8); //Esto me devuelve un alumno compuesto con 5 proxys adentro.
					Student student_Compuesto = new AlumnoAdapter(compuesto); //Lo convierto en student 
					teacher.goToClass(student_Compuesto);// Lo agrego al aula del profesor.
				}
				
				IAlumno alum=(IAlumno)FabricaDeComparables.crearAleatorio(7); //Creo un alumno proxy.
				Student student = new AlumnoAdapter(alum);
				
				teacher.goToClass(student);	
			}
			for(int i = 11 ; i<=20 ; i++)
			{
				IAlumno alum= (IAlumno)FabricaDeComparables.crearAleatorio(6);//Alumno Estudioso sin decorado
				Student student2 = new AlumnoAdapter(alum);
			
				teacher.goToClass(student2);	
			}

			teacher.teachingAClass();
		}
	
		
		

		
	}
}

