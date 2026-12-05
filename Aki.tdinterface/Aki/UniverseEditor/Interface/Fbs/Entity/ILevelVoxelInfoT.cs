using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class ILevelVoxelInfoT
{
	public int LevelId { get; set; }

	public List<IEntityVoxelInfoT> EntityVoxelInfos { get; set; }

	public ILevelVoxelInfoT()
	{
		LevelId = 0;
		EntityVoxelInfos = null;
	}
}
