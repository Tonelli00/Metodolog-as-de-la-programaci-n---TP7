/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 5/4/2025
 * Hora: 17:01
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
namespace Practicas_MDPI
{
//ej 2 practica 3	
public class GeneradorDeDatosAleatorios:Manejador
	{	
		private static GeneradorDeDatosAleatorios unicaInstancia=null ;//Lo creo estatico porque tiene que ser conocido por todos.Aca se va a guardar la instancia cuando exista.
	 	
		static Random random = new Random();
	 	public GeneradorDeDatosAleatorios(Manejador M):base(M)
		{
			
		}
		
		public override int numeroAleatorio(int max)
		{
			return random.Next(max);
		}
		public override string stringAleatorio() 
		{
		
			List<string> nombres = new List<string>{"Luciana","Juan", "Maria", "Carlos", "Ana", "Pedro","Laura", "Luis", "Marta", "Fernando", "Isabel","David", "Elena", "Javier", "Raquel", "Sofia", "Andres", "Pablo", "Beatriz", "Victor", "Patricia"};
			
			int indice=random.Next(0,nombres.Count);
			return nombres[indice];
		}
		
		//GET INSTANCE. Aca creo el punto de acceso a la instancia de generador de datos aleatorios. Si es que la instancia no esta creada se va a crear aca.
		//Es el punto unico de acceso a la instancia.
		
		public static GeneradorDeDatosAleatorios getInstance(Manejador m) //Le pido que me pasen un manejador porque el generador de datos aleatorios necesitan un manejador.
		{
			if(unicaInstancia==null) //Si es que no esta creada. La creo aca
			{
				unicaInstancia = new GeneradorDeDatosAleatorios(m); //Unica intancia,
			}
			return unicaInstancia; //Una vez que la creo la devuelvo.
		} //Es estatico porque pertenece a la clase. De esta forma, va a poder ser utilizado desde afuera.
	}
}
