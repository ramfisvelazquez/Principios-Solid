// ✅ El robot solo implementa ILaboral — no necesita Comer()
public class Robot : ILaboral
{
    public void Trabajar() => Console.WriteLine("[Robot] Trabajando sin parar...");
}
