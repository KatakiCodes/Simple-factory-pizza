using Simple_factory_pizza.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_factory_pizza.Models
{
    internal class PizzaDeMucarela:PizzaBase
    {
        override public void Prepare()
        {
            Console.WriteLine("Preparando a pizza de muçarela");
        }
        public override void Bake()
        {
            Console.WriteLine("Assando a pizza de muçarela");
        }
        public override void Cut()
        {
            Console.WriteLine("Cortando a pizza de muçarela");
        }
        public override void Box()
        {
            Console.WriteLine("Empacotando a pizza de muçarela");
        }
    }
}
