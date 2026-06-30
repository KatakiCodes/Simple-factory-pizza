using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_factory_pizza.Abstractions
{
    public abstract class PizzaBase
    {
        public abstract void Prepare();
        public abstract void Bake();
        public abstract void Cut();
        public abstract void Box();
    }
}
