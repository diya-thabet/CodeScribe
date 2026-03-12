using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using AutoDocGen.Interfaces;

namespace AutoDocGen.Core
{
    /// <summary>
    /// Orchestrates the process of extracting documentation, requesting AI generation,
    /// and formatting the output to disk.
    /// </summary>
    public class DocumentationGeneratorService
    {
        private readonly IAssemblyExtractor _extractor;
        private readonly IAiProvider _aiProvider;
        private readonly IDocumentFormatter _formatter;

        public DocumentationGeneratorService(
            IAssemblyExtractor extractor, 
            IAiProvider aiProvider, 
            IDocumentFormatter formatter)
        {
            _extractor = extractor ?? throw new ArgumentNullException(nameof(extractor));
            _aiProvider = aiProvider ?? throw new ArgumentNullException(nameof(aiProvider));
            _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
        }

        /// <summary>
        /// Runs the full pipeline: Load Assembly -> Extract -> AI Generate -> Format -> Save
        /// </summary>
        public async Task GenerateAsync(string assemblyPath, string outputDirectory)
        {
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            Console.WriteLine($"Extracting metadata from {assemblyPath}...");
            var assemblyMetadata = _extractor.Extract(assemblyPath);

            var options = new JsonSerializerOptions { WriteIndented = true };

            foreach (var ns in assemblyMetadata.Namespaces)
            {
                string nsDir = Path.Combine(outputDirectory, ns.Name);
                if (!Directory.Exists(nsDir)) Directory.CreateDirectory(nsDir);

                foreach (var typeMeta in ns.Types)
                {
                    Console.WriteLine($"Generating docs for {typeMeta.FullName}...");
                    
                    var typeJson = JsonSerializer.Serialize(typeMeta, options);
                    
                    // Call the AI
                    string aiContent = await _aiProvider.GenerateDocumentationAsync(typeJson, "Focus on summarizing what this class does and its responsibilities.");
                    
                    // Format into Markdown
                    string markdown = _formatter.Format(typeMeta, aiContent);

                    // Save to Disk
                    string filePath = Path.Combine(nsDir, $"{typeMeta.Name}.md");
                    await File.WriteAllTextAsync(filePath, markdown);
                    
                    Console.WriteLine($"Saved: {filePath}");
                }
            }

            Console.WriteLine("Documentation generation complete!");
        }
    }
}
