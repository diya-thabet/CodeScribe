using AutoDocGen.Models;
using System.Reflection;

namespace AutoDocGen.Core
{
    /// <summary>
    /// Defines an abstraction for extracting metadata from a compiled assembly.
    /// Used to decouple the documentation generation process from System.Reflection directly.
    /// </summary>
    public interface IAssemblyExtractor
    {
        /// <summary>
        /// Extracts metadata from an assembly given its file path.
        /// </summary>
        /// <param name="assemblyPath">The full path to the .dll or .exe.</param>
        /// <returns>A hierarchical AssemblyMetadata object containing all extracted types and methods.</returns>
        AssemblyMetadata Extract(string assemblyPath);
        
        /// <summary>
        /// Extracts metadata from an already loaded assembly.
        /// </summary>
        /// <param name="assembly">The loaded Assembly object.</param>
        /// <returns>A hierarchical AssemblyMetadata object containing all extracted types and methods.</returns>
        AssemblyMetadata Extract(Assembly assembly);
    }
}
