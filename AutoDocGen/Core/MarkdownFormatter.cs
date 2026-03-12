using AutoDocGen.Models;
using System.Text;

namespace AutoDocGen.Core
{
    /// <summary>
    /// Processes metadata and AI content to generate human-readable Markdown files.
    /// </summary>
    public class MarkdownFormatter : IDocumentFormatter
    {
        /// <inheritdoc />
        public string Format(TypeMetadata metadata, string aiGeneratedContent)
        {
            var sb = new StringBuilder();

            sb.AppendLine($"# {metadata.TypeKind}: {metadata.Name}");
            sb.AppendLine($"**Full Name:** `{metadata.FullName}`");
            sb.AppendLine();
            
            sb.AppendLine("## Overview (AI Generated)");
            sb.AppendLine(aiGeneratedContent.Trim());
            sb.AppendLine();

            if (metadata.Properties.Count > 0)
            {
                sb.AppendLine("## Properties");
                foreach (var prop in metadata.Properties)
                {
                    string access = $"{(prop.CanRead ? "get;" : "")} {(prop.CanWrite ? "set;" : "")}".Trim();
                    sb.AppendLine($"- `{prop.Type} {prop.Name}` {{ {access} }}");
                }
                sb.AppendLine();
            }

            if (metadata.Methods.Count > 0)
            {
                sb.AppendLine("## Methods");
                foreach (var method in metadata.Methods)
                {
                    sb.AppendLine($"### `{method.Name}`");
                    sb.AppendLine($"**Returns:** `{method.ReturnType}`");
                    if (method.Parameters.Count > 0)
                    {
                        sb.AppendLine("**Parameters:**");
                        foreach (var param in method.Parameters)
                        {
                            sb.AppendLine($"- `{param.Type} {param.Name}`");
                        }
                    }
                    else
                    {
                        sb.AppendLine("**Parameters:** None");
                    }
                    sb.AppendLine();
                }
            }

            return sb.ToString();
        }
    }
}
