// ✅ El águila implementa IAveVoladora porque SÍ vuela
public class Aguila : IAveVoladora
{
    public void Volar()   => Console.WriteLine("[Aguila] Volando a gran altura...");
    public void Moverse() => Console.WriteLine("[Aguila] Moviéndose...");
    public void Comer()   => Console.WriteLine("[Aguila] Comiendo...");
}
