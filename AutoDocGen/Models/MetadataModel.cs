using System.Collections.Generic;

namespace AutoDocGen.Models
{
    /// <summary>
    /// Represents the root metadata for an entire assembly.
    /// This forms the top level of the documentation hierarchy.
    /// </summary>
    public class AssemblyMetadata
    {
        /// <summary>
        /// Gets or sets the original name of the assembly (e.g., AutoDocGen.dll).
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the collection of namespaces defined within the assembly.
        /// </summary>
        public List<NamespaceMetadata> Namespaces { get; set; } = new List<NamespaceMetadata>();
    }

    /// <summary>
    /// Represents a single namespace and its constituent types.
    /// </summary>
    public class NamespaceMetadata
    {
        /// <summary>
        /// Gets or sets the full name of the namespace.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the types (classes, interfaces, structs, enums) defined within this namespace.
        /// </summary>
        public List<TypeMetadata> Types { get; set; } = new List<TypeMetadata>();
    }

    /// <summary>
    /// Represents a specific type (e.g., a Class, Interface, Enum, or Struct).
    /// </summary>
    public class TypeMetadata
    {
        /// <summary>
        /// Gets or sets the short name of the type.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the full system name of the type, including its namespace.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the kind of type (e.g., "Class", "Interface", "Enum", "Struct").
        /// </summary>
        public string TypeKind { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the methods exposed by this type.
        /// </summary>
        public List<MethodMetadata> Methods { get; set; } = new List<MethodMetadata>();

        /// <summary>
        /// Gets or sets the properties exposed by this type.
        /// </summary>
        public List<PropertyMetadata> Properties { get; set; } = new List<PropertyMetadata>();
    }

    /// <summary>
    /// Represents a method within a type.
    /// </summary>
    public class MethodMetadata
    {
        /// <summary>
        /// Gets or sets the name of the method.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the fully qualified return type of the method.
        /// </summary>
        public string ReturnType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the parameters expected by this method.
        /// </summary>
        public List<ParameterMetadata> Parameters { get; set; } = new List<ParameterMetadata>();

        /// <summary>
        /// Gets or sets the raw method signature for easy display.
        /// </summary>
        public string MethodSignature { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents a single parameter within a method signature.
    /// </summary>
    public class ParameterMetadata
    {
        /// <summary>
        /// Gets or sets the name of the parameter.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the type of the parameter.
        /// </summary>
        public string Type { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents a property on a given type.
    /// </summary>
    public class PropertyMetadata
    {
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the type returned by the property.
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Indicates whether the property has a public getter.
        /// </summary>
        public bool CanRead { get; set; }

        /// <summary>
        /// Indicates whether the property has a public setter.
        /// </summary>
        public bool CanWrite { get; set; }
    }
}
