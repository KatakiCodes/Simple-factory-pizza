using Simple_factory_pizza.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_factory_pizza.Models
{
    internal class PizzaDeCalabreza : PizzaBase
    {
        public override void Prepare()
        {
            Console.WriteLine("Preparando a pizza de calabreza");
        }
        public override void Bake()
        {
            Console.WriteLine("Assando a pizza de calabreza");
        }
        public override void Cut()
        {
            Console.WriteLine("Cortando a pizza de calabreza");
        }
        public override void Box()
        {
            Console.WriteLine("Empacotando a pizza de calabreza");
        }
    }
}
