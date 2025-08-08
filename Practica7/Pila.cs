/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 28/3/2025
 * Hora: 14:17
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;


namespace Practicas_MDPI
{
	//Punto 4 practica 1
	public class Pila:Coleccionable,Iterable,Ordenable //Implementa iterable porque una pila es iterable.
	{
		private List<Comparable>Elementos;
		private OrdenEnAula1 Ordeninicio,OrdenAulaLlena; //Estos 2 van en orden en aula 1. el parametro de estas funciones es de tipo orden en aula llena.
		private OrdenEnAula2 OrdenLlegaAlumno; 
		
		public Pila()
		{
			this.Elementos=new List<Comparable>();
		}
	
		public Comparable getElementos(int indice){
		return (Comparable)this.Elementos[indice];
		}
		
		public void apilar(Comparable C)
		{
			Elementos.Add(C);
			
			if(Elementos.Count==1 && Ordeninicio!=null)
			{
				Ordeninicio.ejecutar(); //Va a la inteface orden en aula 1. De ahi, esta iterface la implemetna la clase OrdenInicio y ejecuta el metodo. Lo mismo con las demas.
				
			}
			if(OrdenLlegaAlumno !=null){
				OrdenLlegaAlumno.ejecutar(C);
			}
			
			if(Elementos.Count==40 && OrdenAulaLlena!= null)
			{
				OrdenAulaLlena.ejecutar();
			}
			
		}
		public Comparable desapilar(Comparable C)
		{
			Comparable aux=Elementos[Elementos.Count-1];
			Elementos.Remove(Elementos[Elementos.Count-1]); //El ultimo que llega se va primero.
			return aux;
		}
		
		//Metodos de coleccionable
		public int cuantos()
		{
			return Elementos.Count;
		}
		public Comparable minimo()
		{
			Comparable min_Act=Elementos[0];
			for(int i=1;i<cuantos();i++)
			{
				if((Elementos[i].sosMenor(min_Act)))
				{
					min_Act=Elementos[i];
				} 
			}
			return min_Act;
		}
		public Comparable maximo()
		{
			Comparable max_Act=Elementos[0];
			for(int i=1;i<cuantos();i++)
			{
				if((Elementos[i].sosMayor(max_Act)))
				{
					max_Act=Elementos[i];
				} 
			}
			return max_Act;
		}
		public void agregar(Comparable C)
		{
			apilar(C);
		}
		public bool contiene(Comparable C)
		{	
			for(int i=0;i<cuantos();i++)
			{
				if(Elementos[i].sosIgual(C))
				{
					return true;
				}
			}
			return false;
		}
		//Metodos de iterable
		public Iterador crearIterador() //Aca, la pila crea su propio iterador. Que sabe como recorrer pilas
		{
			return new IteradorDePila(this);
		}
		
		//Implemento los metodos de Ordenable.Ej 9 p5. 
		public void setOrdenInicio(OrdenEnAula1 orden)
		{
			this.Ordeninicio=orden; //Aca y en los metodos de abajo lo que se hace es que se setea a mi atributo orden de inicio como el parametro orden de este metodo.
		}
		public void setOrdenLlegaAlumno(OrdenEnAula2 orden)
		{
			this.OrdenLlegaAlumno=orden;
		}
		public void setOrdenAulaLlena(OrdenEnAula1 orden){
			this.OrdenAulaLlena=orden;
		
		}
	}
}
