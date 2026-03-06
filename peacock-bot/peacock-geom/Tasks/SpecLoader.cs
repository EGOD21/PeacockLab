using System.Text.Json;

namespace PeacockGeom.Tasks;

public static class SpecLoader
{
    public static ModelSpec Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Spec file not found: {path}");
        }

        string json = File.ReadAllText(path);

        ModelSpec? spec = JsonSerializer.Deserialize<ModelSpec>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (spec is null)
        {
            throw new InvalidOperationException("Failed to deserialize model spec.");
        }

        return spec;
    }
}