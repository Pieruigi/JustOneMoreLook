namespace JOML
{
    public interface IAnomalyRandomizer
    {
        bool CanGenerateAnomaly();
        bool TryGenerateAnomaly();
    }
}
