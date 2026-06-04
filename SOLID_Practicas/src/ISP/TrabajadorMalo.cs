// ❌ CÓDIGO MALO — Viola ISP: Robot forzado a implementar Comer()
public interface ITrabajadorMalo
{
    void Trabajar();
    void Comer();
}

public class RobotMalo : ITrabajadorMalo
{
    public void Trabajar() => Console.WriteLine("Trabajando...");
    public void Comer()    => throw new Exception("¡Los robots no comen! ISP violado.");
}
