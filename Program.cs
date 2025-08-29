// See https://aka.ms/new-console-template for more information
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

Console.WriteLine("Hello, World!");
public class Coche
{
    public string? Marca { get; set; }

    public int velocidad { get; set; }

    public Coche(string marca, int velocidad)
    {
        Marca = marca;
        this.velocidad = velocidad;
    }
    public void Acelerar(int cantidad)
    {
        velocidad += cantidad;
        Console.WriteLine($"El coche {Marca} ha acelerado. Nueva velocidad: {velocidad} km/h");
    }
    public void Frenar(int cantidad)
    {
        velocidad -= cantidad;
        if (velocidad < 0) velocidad = 0;
        Console.WriteLine($"El coche {Marca} ha frenado. Nueva velocidad: {velocidad} km/h");
    }

}
class Program1
{
    public static void Main(string[] args)
    {
        Coche coche1 = new Coche("Tesla", 0);
        coche1.Acelerar(50);
        coche1.Frenar(20);

        Coche coche2 = new Coche("Ferrari", 0);
        coche2.Acelerar(50);
        coche2.Frenar(20);

        coche1 cochenuevo = new coche1();
        cochenuevo.Velocidad = (100);

        vehiculo1 vehiculo2 = new Coche3();
        vehiculo2.SonarClaxon();

         Perro x = new Perro("anibal", 5);
        x.HacerSonido();

        Gato y = new Gato("michi", 3);
        y.HacerSonido();
    }
}

// encapsulamiento

public class coche1
{

    private int velocidad;

    public int Velocidad
    {
        get { return velocidad; }
        set
        {
            if (value >= 0)
            {
                velocidad = value;
            }
            else
            {
                Console.WriteLine("La velocidad no puede ser negativa.");

            }
        }


    }

}






// herencia
public class Vehiculo
{
    public string? Marca { get; set; }
    public void arrancar()
    {
        Console.WriteLine("El vehículo ha arrancado.");
    }

}

// Clase hijo
public class Coche2 : Vehiculo
{
    public void acelerar()
    {
        Console.WriteLine("El Coche2 está acelerando.");
    }

}

class Program2
{
    public static void Main(string[] args)
    {
        Coche coche1 = new Coche("Tesla", 0);
        coche1.Acelerar(50);
        coche1.Frenar(20);

        Coche coche2 = new Coche("Ferrari", 0);
        coche2.Acelerar(50);
        coche2.Frenar(20);

        coche1 cochenuevo = new coche1();
        cochenuevo.Velocidad = (100);

        Vehiculo vehiculo1 = new Vehiculo();
        vehiculo1.arrancar();

       

    }
}

// polmorfismo
public class vehiculo1
{
    public virtual void SonarClaxon()
    {
        Console.WriteLine("El vehículo hace un sonido: Beep Beep");
    }


}

public class Coche3 : vehiculo1
{
    public override void SonarClaxon()
    {
        Console.WriteLine("El coche hace un sonido de claxon: Beep Beep");
    }
}

// ejercicios
public interface Imascota   

{
    void HacerSonido();
}
public class Perro : Imascota
{

    public string? Nombre { get; set; }
    public int Edad { get; set; }

    public Perro(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    public void HacerSonido()
    {
        Console.WriteLine($"El perro {Nombre} edad {Edad} hace: Guau Guau");
    }
}




public class Gato : Imascota
{
    public string? Nombre { get; set; }
    public int Edad { get; set; }

    public Gato(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    public void HacerSonido()
    {
        Console.WriteLine($"El gato {Nombre} edad {Edad} hace: Miau Miau");
    }
} 
  