/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 23/5/2025
 * Hora: 02:05
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	/// <summary>
	/// Description of Manejador.	
	/// </summary>
	public abstract class Manejador
	{
		private Manejador sucesor;
		public Manejador(Manejador M)
		{
			this.sucesor=M ;
		}
		
		//Lo que te obliga este manejador es que tenes que implementar la interfaz publica de cada objeto que compone la jerarquia.(En nuestro caso,
		//lector de datos aleatorios y generador de datos aleatorios ahora van a tener que implementa manejador.)
		
		//Implemento la interfaz publica de estos 2: 
		//Para Lector de datos:
		
		public virtual int numeroPorTeclado()
		{
			if(sucesor!=null) //Si es que hay un sucesor disponible. Le paso el problema a el.
			{
				return sucesor.numeroPorTeclado(); 
			}
			return 0 ; // Si no hay nadie que lo pueda resolver (Es decir, no hay un sucesor) que retorne 0
		}
		public virtual string stringPorTeclado()
		{
			if(sucesor!=null) //Si es que hay un sucesor disponible. Le paso el problema a el.
			{
				return sucesor.stringPorTeclado(); 
			}
			return ""; //--> Por lo mismo que antes, si es que no hay sucesor que retorne un string vacio.
			
		}
		
		//Para generador de datos aleatorios
		
		public virtual int numeroAleatorio(int max)
		{
			if(sucesor!= null)
			{
			return sucesor.numeroAleatorio(max);
			}
			return 0;
			
		}
		//en todos estos casos siempre se va aresolver el problema. Porque las unicas formas de crear alumnos o eran aleatorias o por teclado.
		
		public virtual string stringAleatorio() 
		{
			if(sucesor!=null)
			{
				return sucesor.stringAleatorio();
			}
			return "";
		}
		//Implento la interfaz publica de obtencion de datos.
		public virtual double numeroDesdeArchivo(double max){
			if(sucesor!=null)
			{
				return sucesor.numeroDesdeArchivo(max);
			}
			return 0; //Si es que no hay un sucesor retorna 0.
		}
		
		public virtual string stringDesdeArchivo(int cant){
			if(sucesor!=null)
			{
				return sucesor.stringDesdeArchivo(cant);
			}
			return ""; //Si es que no hay sucesor retorna un string vacio
		}
		
	}
}
