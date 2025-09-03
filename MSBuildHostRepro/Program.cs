namespace MSBuildHostRepro;

class Program
{
    static async Task Main(string[] args)
    {
        var projectPath = Path.GetFullPath(Path.Combine("..", "..", "..", "MSBuildHostRepro.csproj"));
        if (!File.Exists(projectPath))
        {
            projectPath = Path.GetFullPath("MSBuildHostRepro.csproj");
        }

        if (!File.Exists(projectPath))
        {
            projectPath = Path.GetFullPath(Path.Combine("MSBuildHostRepro", "MSBuildHostRepro.csproj"));
        }

        await SimpleProjectLoader.Loader.LoadAsync(projectPath);
    }
}
