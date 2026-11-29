using System.Collections.Generic;

namespace CSharpScript.Game.Module.BossPiling;

public class BossPilingLevelDetailInfo : IBossPilingLevelDetailInfo
{
	public bool IsFirst { get; set; }

	public List<BossPilingLevelDescInfo> LevelList { get; set; }
}
