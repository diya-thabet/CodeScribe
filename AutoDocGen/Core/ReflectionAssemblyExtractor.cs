using AutoDocGen.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AutoDocGen.Core
{
    /// <summary>
    /// Concrete implementation of IAssemblyExtractor that uses System.Reflection.
    /// </summary>
    public class ReflectionAssemblyExtractor : IAssemblyExtractor
    {
        /// <inheritdoc />
        public AssemblyMetadata Extract(string assemblyPath)
        {
            if (string.IsNullOrWhiteSpace(assemblyPath))
                throw new ArgumentException("Assembly path cannot be null or empty.", nameof(assemblyPath));

            Assembly assembly = Assembly.LoadFrom(assemblyPath);
            return Extract(assembly);
        }

        /// <inheritdoc />
        public AssemblyMetadata Extract(Assembly assembly)
        {
            if (assembly == null)
                throw new ArgumentNullException(nameof(assembly));

            var metadata = new AssemblyMetadata
            {
                Name = assembly.GetName().Name ?? "UnknownAssembly"
            };

            var exportableTypes = assembly.GetExportedTypes();
            var namespaces = exportableTypes
                .GroupBy(t => t.Namespace ?? "GlobalNamespace")
                .OrderBy(g => g.Key);

            foreach (var nsGroup in namespaces)
            {
                var nsMetadata = new NamespaceMetadata { Name = nsGroup.Key };

                foreach (var type in nsGroup)
                {
                    var typeMetadata = ExtractTypeMetadata(type);
                    nsMetadata.Types.Add(typeMetadata);
                }

                metadata.Namespaces.Add(nsMetadata);
            }

            return metadata;
        }

        private TypeMetadata ExtractTypeMetadata(Type type)
        {
            var metadata = new TypeMetadata
            {
                Name = type.Name,
                FullName = type.FullName ?? type.Name,
                TypeKind = GetTypeKind(type)
            };

            // Extract Methods (Public Instance and Static, excluding Property Getters/Setters)
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                              .Where(m => !m.IsSpecialName); // Ignore get/set auto-methods

            foreach (var method in methods)
            {
                metadata.Methods.Add(ExtractMethodMetadata(method));
            }

            // Extract Properties
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
            foreach (var prop in properties)
            {
                metadata.Properties.Add(new PropertyMetadata
                {
                    Name = prop.Name,
                    Type = prop.PropertyType.Name,
                    CanRead = prop.CanRead,
                    CanWrite = prop.CanWrite
                });
            }

            return metadata;
        }

        private MethodMetadata ExtractMethodMetadata(MethodInfo method)
        {
            var meta = new MethodMetadata
            {
                Name = method.Name,
                ReturnType = method.ReturnType.Name,
                MethodSignature = method.ToString() ?? method.Name
            };

            foreach (var param in method.GetParameters())
            {
                meta.Parameters.Add(new ParameterMetadata
                {
                    Name = param.Name ?? "unknown",
                    Type = param.ParameterType.Name
                });
            }

            return meta;
        }

        private string GetTypeKind(Type type)
        {
            if (type.IsInterface) return "Interface";
            if (type.IsEnum) return "Enum";
            if (type.IsValueType) return "Struct";
            return "Class";
        }
    }
}
