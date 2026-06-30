using Simple_factory_pizza.Factories;

Console.WriteLine("Digite o tipo de pizza que deseja (m para muçarela, c para calabreza): ");
char type = Console.ReadKey().KeyChar;
Console.WriteLine();
var pizzaFactory = new PizzaFactory(type);