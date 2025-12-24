using System;
using System.Collections.Generic;

namespace practicaPilas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string expresion = "(2+3) * (4+(5-1))";
            Stack<char> pila = new Stack<char>();
            int contador = 0;

            foreach(char caracter in expresion)
            {
                if(caracter == '(')
                {
                    pila.Push(caracter);
                    contador++;
                }
                else if (caracter == ')') 
                {
                    if(pila.Count == 0)
                    {
                        contador = 1;
                    }
                    else
                    {
                        pila.Pop();
                        contador--;
                    }
                }
            }

            if(contador == 0 && pila.Count == 0)
            {
                Console.WriteLine("La expresion esta balanceada");
            }
            else
            {
                Console.WriteLine("La expresion no esta balanceada");
            }
        }
    }
}