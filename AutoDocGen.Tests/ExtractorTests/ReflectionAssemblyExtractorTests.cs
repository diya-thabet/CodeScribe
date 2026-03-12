using System.Linq;
using AutoDocGen.Core;
using AutoDocGen.Models;
using FluentAssertions;
using Xunit;

namespace AutoDocGen.Tests.ExtractorTests
{
    public class ReflectionAssemblyExtractorTests
    {
        [Fact]
        public void Extract_WhenGivenValidAssembly_ExtractsCurrentAssemblyMetadata()
        {
            // Arrange
            var extractor = new ReflectionAssemblyExtractor();
            var currentAssembly = typeof(ReflectionAssemblyExtractorTests).Assembly;

            // Act
            var result = extractor.Extract(currentAssembly);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("AutoDocGen.Tests");
            
            var testNamespace = result.Namespaces.FirstOrDefault(ns => ns.Name == "AutoDocGen.Tests.ExtractorTests");
            testNamespace.Should().NotBeNull();

            var testClass = testNamespace!.Types.FirstOrDefault(t => t.Name == "ReflectionAssemblyExtractorTests");
            testClass.Should().NotBeNull();
            testClass!.TypeKind.Should().Be("Class");
            
            var testMethod = testClass.Methods.FirstOrDefault(m => m.Name == "Extract_WhenGivenValidAssembly_ExtractsCurrentAssemblyMetadata");
            testMethod.Should().NotBeNull();
        }

        [Fact]
        public void Extract_WithModelsAssembly_FindsProperties()
        {
            // Arrange
            var extractor = new ReflectionAssemblyExtractor();
            var targetAssembly = typeof(AssemblyMetadata).Assembly; // The AutoDocGen Assembly

            // Act
            var result = extractor.Extract(targetAssembly);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("AutoDocGen");

            var modelsNamespace = result.Namespaces.FirstOrDefault(ns => ns.Name == "AutoDocGen.Models");
            modelsNamespace.Should().NotBeNull("Because the models namespace should be present in the extracted assembly");

            var assemblyMetadataType = modelsNamespace!.Types.FirstOrDefault(t => t.Name == "AssemblyMetadata");
            assemblyMetadataType.Should().NotBeNull();

            var nameProperty = assemblyMetadataType!.Properties.FirstOrDefault(p => p.Name == "Name");
            nameProperty.Should().NotBeNull();
            nameProperty!.CanRead.Should().BeTrue();
            nameProperty.CanWrite.Should().BeTrue();
        }
    }
}
