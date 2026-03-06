using PicoGK;
using PeacockGeom.Tasks;

namespace PeacockGeom;

public static class Program
{
    public static void Main(string[] args)
    {
        Library.Go(
            0.75f,
            GeneratedTask.Task
        );
    }
}