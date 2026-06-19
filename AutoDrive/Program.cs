using AutoDrive;

internal class Program
{
    static void Main(string[] args)
    {
        List<Vehiculo> inventario = new List<Vehiculo>();

        inventario.Add(new AutoElectrico { Marca = "Tesla", Autonomia = 500 });
        inventario.Add(new Camioneta { Marca = "Toyota Hilux", Traccion4x4 = true });
        inventario.Add(new AutoElectrico { Marca = "Nissan Leaf", Autonomia = 270 });
        inventario.Add(new Camioneta { Marca = " ", Traccion4x4 = false });

        Console.WriteLine("=== 🚗 SISTEMA DE PRUEBA: AUTODRIVE 🚗 ===");
        Console.WriteLine();

        foreach (var vehiculo in inventario)
        {
            string reporteArranque = vehiculo.Arrancar();
            Console.WriteLine(reporteArranque);
        }

        Console.ReadLine();
    }
}