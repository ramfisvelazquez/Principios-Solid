// ✅ El humano implementa AMBAS interfaces porque trabaja Y come
public class Humano : ILaboral, IBiologico
{
    public void Trabajar() => Console.WriteLine("[Humano] Trabajando...");
    public void Comer()    => Console.WriteLine("[Humano] Comiendo...");
}
