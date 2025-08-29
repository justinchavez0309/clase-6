# Programación Orientado a Obejtos con Csharp

### Como crear un proyecto en c# en consola
```bash
dotnet new console
```
### Estructura de una clase
```bash
dotnet new console
```csharp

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
```
- iniciar git
```bash
git init
```

agregar todos los cambios
```bash
git add .
```
git commit -m "primera versión"
```bash
Para verificar la rama
```bash
git branch
```