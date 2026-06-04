// ✅ Implementación para cliente VIP
public class DescuentoVIP : IDescuento
{
    public double Calcular(double monto)
    {
        Console.WriteLine("[DescuentoVIP] Aplicando 10%");
        return monto * 0.10;
    }
}
