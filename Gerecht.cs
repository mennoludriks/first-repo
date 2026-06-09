using System;

public class Gerecht
{
    public float prijs;
    public string naam;

    public Gerecht() { }
    public void Bestel()
    {
        Console.WriteLine($"Bestelling geplaatst: {naam} - €{prijs}");
    }
}