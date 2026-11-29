using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IPipelineConfigT
{
	public List<int> VoxelLevels { get; set; }

	public byte NullMask { get; set; }

	public IPipelineConfigT()
	{
		VoxelLevels = null;
		NullMask = 0;
	}
}
