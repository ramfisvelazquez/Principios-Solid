// ✅ El pingüino solo implementa IAve — nunca promete volar
public class Pinguino : IAve
{
    public void Moverse() => Console.WriteLine("[Pingüino] Nadando y caminando...");
    public void Comer()   => Console.WriteLine("[Pingüino] Comiendo peces...");
}
