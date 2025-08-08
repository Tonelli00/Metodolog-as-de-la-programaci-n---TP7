/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 5/4/2025
 * Hora: 17:56
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using ObtencionDeDatos;
namespace Practicas_MDPI
{
	//ej 4 practica 2
	public abstract class FabricaDeComparables
	{
		
		protected Manejador responsable; //Este es el que va a estar encargado de generar los datos en cada uno de las fabricas. Si puede resolverlo lo hace sino pasa el problema al sucesor.
		
		
		
		//ESTE CLASE NO CREA EL COMPARABLE. CREA LA FABRICA QUE CREA EL COMPARABLE
		//METODOS DE CLASE (Son comunes a todas las clases)	
		
		public static Comparable crearAleatorio(int opcion) //Recibe una opcion por las opciones que hay para crear.
		{
			FabricaDeComparables fabrica = null; //Creo una instancia de fabrica que dsp va a ser cambiada segun la fabrica que se quiera.
			
			switch (opcion) { //ACA SOLAMENTE SE CREA LA FABRICA DEPENDIENDO DE QUE SE QUIERA CREAR y en el return se ccrea el comparable
				case 1: //crear numero
					fabrica = new FabricaDeNumeros();break;
					
				case 2: //crear alumno
					fabrica = new FabricaDeAlumnos();break;
				case 3: //crea profesores
					fabrica = new FabricaDeProfesores();break;
				case 4://crear alumno estudioso aleatorio
					fabrica = new FabricaDeAlumnoEstudioso();break;
				case 5://Crea alumnos decorados de forma aleatoria
					fabrica = new FabricaDeAlumnosDecorados();break;
				case 6: //Crea alumnos estudiosos decorados
					fabrica = new FabricaDeAlumnosEstudiososDecorados();break;
				case 7: //Crea alumnos proxy 
					fabrica = new FabricaDeAlumnoProxy();break;
				case 8: //Crea alumnos compuestos
					fabrica = new FabricaDeAlumnosCompuestos();break;
			}
			return fabrica.crearAleatorio();
		}
		
		public static Comparable crearPorTeclado(int opcion)
		{
		FabricaDeComparables fabrica = null;
		
		switch(opcion)
		{
			case 1://crea numeros por teclado
				fabrica = new FabricaDeNumeros();break;
			case 2: //crea alumnos por teclado
				fabrica = new FabricaDeAlumnos();break;
			case 3: //crea profesores por teclado
				fabrica = new FabricaDeProfesores();break;
			case 4://crear alumno estudioso por teclado
				fabrica = new FabricaDeAlumnoEstudioso();break;
			case 5://Crea alumnos decorados por teclado
				fabrica = new FabricaDeAlumnosDecorados();break;
			case 6: //Crea alumnos estudiosos decorados por teclado
				fabrica = new FabricaDeAlumnosEstudiososDecorados();break;
			case 7: //Crea alumnos proxy por teclado
				fabrica = new FabricaDeAlumnoProxy();break;
			case 8: //Crea alumnos compuestos por tecado
					fabrica = new FabricaDeAlumnosCompuestos();break; //Devuelve un alumno compuesto con 5 proxys adentro  
		}
		return fabrica.crearPorTeclado();
		}
		
		public static Comparable crearDesdeArchivo(int opcion)
		{
		FabricaDeComparables fabrica = null;
		
		switch(opcion)
		{
			case 1://crea numeros por teclado
				fabrica = new FabricaDeNumeros();break;
			case 2: //crea alumnos por teclado
				fabrica = new FabricaDeAlumnos();break;
			case 3: //crea profesores por teclado
				fabrica = new FabricaDeProfesores();break;
			case 4://crear alumno estudioso por teclado
				fabrica = new FabricaDeAlumnoEstudioso();break;
			case 5://Crea alumnos decorados por teclado
				fabrica = new FabricaDeAlumnosDecorados();break;
			case 6: //Crea alumnos estudiosos decorados por teclado
				fabrica = new FabricaDeAlumnosEstudiososDecorados();break;
			case 7: //Crea alumnos proxy por teclado
				fabrica = new FabricaDeAlumnoProxy();break;
			case 8: //Crea alumnos compuestos por tecado
					fabrica = new FabricaDeAlumnosCompuestos();break; //Devuelve un alumno compuesto con 5 proxys adentro  
		}
			return fabrica.crearDesdeArchivo();
		}
		
		//METODOS DE INSTANCIA (Se los paso a las subclases para que lo implementen) Son 2 porque tiene que haber 1 para cada metodo estatico. 
		//Este enseña como se crea cada comparable, pero el que lo crea es el creador puntual.
		
		public abstract Comparable crearAleatorio();
		public abstract Comparable crearPorTeclado();
		public abstract Comparable crearDesdeArchivo();
		
		protected void GeneradorDeCadenaDeResponsables() //Al ultimo que le llega es al que esta mas adentro. es decir al lector de datos
		{
			LectorDeDatos m1= new LectorDeDatos(null); //Le paso como parametro null porque no tiene a nadie mas como sucesor para pasarle el problema.En caso de que no sepa resolver, devuelve la respuesta default.
			
			//Aca, uso el new. Esto no esta mal, pero se van a crear distintas intancias de generador de datos aleatorios
			//GeneradorDeDatosAleatorios m2=new GeneradorDeDatosAleatorios(m1); //Como se que por atras esta el lector. Si es que no se resolver el problema, se lo paso a el
			//Entonces, tengo que implementar una forma para que solo se pueda crear una clase.
			
			GeneradorDeDatosAleatorios m2= GeneradorDeDatosAleatorios.getInstance(m1); //Aca creo una unica intancia de generador de datos aleatorios
			
			
			//Lo mismo hago para lector de archivos.
			
			//LectorDeArchivos m3 = new LectorDeArchivos(m2); //Si es que no sabe resolver la peticion le pasa el problema al sucesor. Es decir al manejador 2.
			
			LectorDeArchivos m3 = LectorDeArchivos.getInstance(m2);//Aca creo la unica instancia de lector de archivos.	
			
			this.responsable = m3; //¿y porque le pido a el primero? porque es el primero que esta en la cadena 
		}
		
	}
}
