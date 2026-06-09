namespace VlammendVarken
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Gerecht pizza = new Gerecht();
            pizza.naam = "Pizza";
            pizza.prijs = 7.99f;
            pizza.Bestel();

            Gerecht hamburger = new Gerecht();

            hamburger.naam = "Hamburger";
            hamburger.prijs = 6.50f;
            hamburger.Bestel();
        }
    }
}