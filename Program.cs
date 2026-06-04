using System;

internal class Veiculo
{
    public string Marca = "Ford";
    public string Modelo = "Mustang";
    public string Color = "Rojo";

    public void Encender()
    {
        Console.WriteLine("Vehículo encendido!");
    }

    public static void EncenderFarolDelantero()
    {
        Console.WriteLine("Farol delantero encendido.");
    }

    public void Apagar()
    {
        Console.WriteLine("Vehículo apagado.");
    }

    public void ApagarFarolDelantero()
    {
        Console.WriteLine("Farol delantero apagado.");
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        Veiculo auto = new Veiculo();

        auto.Encender();
        Veiculo.EncenderFarolDelantero();
        auto.Apagar();

        Console.ReadKey();
    }
}