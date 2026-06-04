// ❌ CÓDIGO MALO — Viola LSP: Pinguino rompe el contrato de la clase base
public class AveMala
{
    public virtual void Volar()
    {
        Console.WriteLine("Volando...");
    }
}

public class PingüinoMalo : AveMala
{
    public override void Volar()
    {
        throw new Exception("¡Los pingüinos no vuelan! LSP violado.");
    }
}
