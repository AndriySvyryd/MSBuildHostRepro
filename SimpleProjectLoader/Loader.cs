using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis.MSBuild;

namespace SimpleProjectLoader
{
    public class Loader
    {
        static public async Task LoadAsync(string path)
        {
            try
            {
                Console.WriteLine("MSBuildWorkspace Loading Demo");
                Console.WriteLine("==================================");

                // Register MSBuild defaults if not already registered
                if (!MSBuildLocator.IsRegistered)
                {
                    Console.WriteLine("Registering MSBuild defaults...");
                    MSBuildLocator.RegisterDefaults();
                }
                else
                {
                    Console.WriteLine("MSBuild is already registered.");
                }

                Console.WriteLine($"Current directory: {Environment.CurrentDirectory}");
                Console.WriteLine($"Loading project: {path}");

                if (!File.Exists(path))
                {
                    Console.WriteLine($"ERROR: Project file not found at {path}");
                    return;
                }

                // Create MSBuildWorkspace and load the project
                using var workspace = MSBuildWorkspace.Create();

                // Configure workspace to load metadata for referenced projects
                workspace.LoadMetadataForReferencedProjects = true;

                // Check for any workspace diagnostics
                workspace.WorkspaceFailed += (sender, e) =>
                {
                    Console.WriteLine($"Workspace failed: {e.Diagnostic.Kind} - {e.Diagnostic.Message}");
                };

                Console.WriteLine("Opening project with MSBuildWorkspace...");
                var project = await workspace.OpenProjectAsync(path);

                // Print project information
                Console.WriteLine($"Project name: {project.Name}");
                Console.WriteLine($"Project ID: {project.Id}");
                Console.WriteLine($"Assembly name: {project.AssemblyName}");
                Console.WriteLine($"Language: {project.Language}");
                Console.WriteLine($"Target framework: {project.ParseOptions?.DocumentationMode}");

                // Print project references
                Console.WriteLine($"Project references count: {project.ProjectReferences.Count()}");
                foreach (var projectRef in project.ProjectReferences)
                {
                    Console.WriteLine($"  - {projectRef.ProjectId}");
                }

                // Print metadata references
                Console.WriteLine($"Metadata references count: {project.MetadataReferences.Count()}");
                var firstFewRefs = project.MetadataReferences.Take(5);
                foreach (var metadataRef in firstFewRefs)
                {
                    Console.WriteLine($"  - {metadataRef.Display}");
                }
                if (project.MetadataReferences.Count() > 5)
                {
                    Console.WriteLine($"  ... and {project.MetadataReferences.Count() - 5} more");
                }

                // Print documents
                Console.WriteLine($"Documents count: {project.Documents.Count()}");
                foreach (var document in project.Documents)
                {
                    Console.WriteLine($"  - {document.Name} ({document.FilePath})");
                }

                // Check for workspace diagnostics
                if (workspace.Diagnostics.Any())
                {
                    Console.WriteLine("\nWorkspace diagnostics:");
                    foreach (var diagnostic in workspace.Diagnostics)
                    {
                        Console.WriteLine($"  {diagnostic.Kind}: {diagnostic.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("\nNo workspace diagnostics.");
                }

                Console.WriteLine("\nProject loaded successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}
