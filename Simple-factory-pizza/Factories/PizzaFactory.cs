using Simple_factory_pizza.Abstractions;
using Simple_factory_pizza.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_factory_pizza.Factories
{
    public sealed class PizzaFactory
    {
        PizzaBase? pizza;
        public PizzaFactory(char type)
        {
            switch(type)
            {
                case 'm':
                    pizza = new PizzaDeMucarela();
                    pizza.Prepare();
                    pizza.Bake();
                    pizza.Cut();
                    pizza.Box();
                    break;
                case 'c':
                    pizza = new PizzaDeCalabreza();
                    pizza.Prepare();
                    pizza.Bake();
                    pizza.Cut();
                    pizza.Box();
                    break;
                default:
                    ThrowTypeNotFoundError();
                    break;
            }
        }
        private void ThrowTypeNotFoundError() =>Console.WriteLine($"Tipo de pizza não encontrado");
    }
}
