using System.Collections.Generic;

namespace CSharpScript.Game.Module.BossPiling;

public interface IBossPilingLevelDetailInfo
{
	bool IsFirst { get; set; }

	List<BossPilingLevelDescInfo> LevelList { get; set; }
}
