using PicoGK;
using System.Numerics;

namespace PeacockGeom.Tasks;

public static class GeneratedTask
{
    public static void Task()
    {
        string specPath = Path.Combine(AppContext.BaseDirectory, "Specs", "current_spec.json");
        ModelSpec spec = SpecLoader.Load(specPath);

        switch (spec.PartType.ToLowerInvariant())
        {
            case "pipe":
                BuildPipe(spec);
                break;

            case "tower":
                BuildTower(spec);
                break;

            case "manifold":
            default:
                BuildManifold(spec);
                break;
        }
    }

    private static void BuildManifold(ModelSpec spec)
    {
        Lattice lat = new();

        Vector3 mainStart = new(0, 0, 0);
        Vector3 mainEnd = new(0, 0, spec.MainLengthMm);

        lat.AddBeam(
            mainStart,
            spec.MainRadiusMm,
            mainEnd,
            spec.MainRadiusMm,
            spec.CapEnds
        );

        float centeredOffset = ((spec.OutletCount - 1) * spec.OutletSpacingMm) / 2f;

        for (int i = 0; i < spec.OutletCount; i++)
        {
            float z = (spec.MainLengthMm * 0.5f) + (i * spec.OutletSpacingMm) - centeredOffset;

            Vector3 outletStart = new(0, 0, z);
            Vector3 outletEnd = new(spec.OutletLengthMm, 0, z);

            lat.AddBeam(
                outletStart,
                spec.OutletRadiusMm,
                outletEnd,
                spec.OutletRadiusMm,
                spec.CapEnds
            );
        }

        Voxels vox = new(lat);
        Library.oViewer().Add(vox, 0x55CCFF);
    }

    private static void BuildPipe(ModelSpec spec)
    {
        Lattice lat = new();

        Vector3 start = new(0, 0, 0);
        Vector3 end = new(spec.MainLengthMm, 0, 0);

        lat.AddBeam(
            start,
            spec.MainRadiusMm,
            end,
            spec.MainRadiusMm,
            spec.CapEnds
        );

        Voxels vox = new(lat);
        Library.oViewer().Add(vox, 0x33DD88);
    }

    private static void BuildTower(ModelSpec spec)
    {
        Lattice lat = new();

        Vector3 baseCenter = new(0, 0, 0);
        Vector3 topCenter = new(0, 0, spec.MainLengthMm);

        lat.AddBeam(
            baseCenter,
            spec.MainRadiusMm,
            topCenter,
            spec.MainRadiusMm * 0.65f,
            spec.CapEnds
        );

        float braceRadius = Math.Max(2f, spec.MainRadiusMm * 0.25f);
        float spread = spec.MainRadiusMm * 2.5f;

        lat.AddBeam(new Vector3(-spread, -spread, 0), braceRadius, topCenter, braceRadius, true);
        lat.AddBeam(new Vector3(spread, -spread, 0), braceRadius, topCenter, braceRadius, true);
        lat.AddBeam(new Vector3(-spread, spread, 0), braceRadius, topCenter, braceRadius, true);
        lat.AddBeam(new Vector3(spread, spread, 0), braceRadius, topCenter, braceRadius, true);

        Voxels vox = new(lat);
        Library.oViewer().Add(vox, 0xFFAA33);
    }
}