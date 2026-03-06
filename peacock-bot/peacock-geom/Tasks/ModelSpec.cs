namespace PeacockGeom.Tasks;

public sealed class ModelSpec
{
    public string PartType { get; set; } = "manifold";
    public float MainLengthMm { get; set; } = 120f;
    public float MainRadiusMm { get; set; } = 10f;
    public int OutletCount { get; set; } = 3;
    public float OutletSpacingMm { get; set; } = 22f;
    public float OutletLengthMm { get; set; } = 35f;
    public float OutletRadiusMm { get; set; } = 5f;
    public bool CapEnds { get; set; } = true;
}