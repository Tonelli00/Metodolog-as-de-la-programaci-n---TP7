using System;
using MetodologíasDeProgramaciónI;

namespace Practicas_MDPI
{
	class Program
	{	
		//Patrones Singleton Y Chain Of Responsability.
		
		public static void Main(string[] args)
		{
			
			darClases();
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
		
		public static void darClases()
		{

			Teacher teacher = new Teacher();	
			
			for(int i = 1 ; i<=6 ; i++)
			{
				if(i==1) //Lo pongo igual a 1 para que el primero que se cree sea un alumno compuesto.
				{
					IAlumno compuesto = (IAlumno)FabricaDeComparables.crearDesdeArchivo(8); //Esto me devuelve un alumno compuesto con 5 alumnos adentro (creados desde archivo).
					Student student_Compuesto = new AlumnoAdapter(compuesto); //Lo convierto en student 
					teacher.goToClass(student_Compuesto);// Lo agrego al aula del profesor.
				}
				
				IAlumno alum=(IAlumno)FabricaDeComparables.crearAleatorio(5); //Creo un alumno aleatorio.
				Student student = new AlumnoAdapter(alum);
				teacher.goToClass(student);	
			}
			for(int i = 1 ; i<=2 ; i++)
			{
				Console.WriteLine("Creando el alumno estudioso nro:{0}",i);
				IAlumno alum= (IAlumno)FabricaDeComparables.crearPorTeclado(6);//Alumno Estudioso sin decorado
				Student student2 = new AlumnoAdapter(alum);
				teacher.goToClass(student2);	
			}	

			teacher.teachingAClass();
		}
	}
}