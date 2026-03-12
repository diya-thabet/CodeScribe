using System.Threading.Tasks;

namespace AutoDocGen.Interfaces
{
    /// <summary>
    /// Defines an abstraction for communicating with underlying AI Language Models (LLMs).
    /// Implementing this interface allows swapping between local engines (like Ollama)
    /// and remote APIs (like OpenAI) transparently, in adherence with Open/Closed Principle.
    /// </summary>
    public interface IAiProvider
    {
        /// <summary>
        /// Generates human-readable Markdown documentation given JSON metadata of code components.
        /// </summary>
        /// <param name="metadataJson">The serialized JSON representation of a Type, Method, or Assembly to be documented.</param>
        /// <param name="promptContext">Additional contextual prompting instructions to shape the LLM output.</param>
        /// <returns>A string containing the structured Markdown documentation returned by the LLM.</returns>
        Task<string> GenerateDocumentationAsync(string metadataJson, string promptContext = "");
    }
}
