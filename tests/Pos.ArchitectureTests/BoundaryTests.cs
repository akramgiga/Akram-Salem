using Xunit;
namespace Pos.ArchitectureTests;
public class BoundaryTests { [Fact] public void Building_blocks_are_present() { var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../src/BuildingBlocks/Pos.SharedKernel/Pos.SharedKernel.csproj")); Assert.True(File.Exists(path), path); } }
