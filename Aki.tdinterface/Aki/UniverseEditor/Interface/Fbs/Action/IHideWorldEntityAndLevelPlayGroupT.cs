using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideWorldEntityAndLevelPlayGroupT
{
	public EHideType Type { get; set; }

	public List<int> HideRangeEntities { get; set; }

	public List<int> ExcludeEntities { get; set; }

	public List<int> ExcludeLevelPlays { get; set; }

	public List<int> AppendEntities { get; set; }

	public List<int> AppendLevelPlays { get; set; }

	public byte NullMask { get; set; }

	public IHideWorldEntityAndLevelPlayGroupT()
	{
		Type = EHideType.WorldMonsterAndMonsterTreasure;
		HideRangeEntities = null;
		ExcludeEntities = null;
		ExcludeLevelPlays = null;
		AppendEntities = null;
		AppendLevelPlays = null;
		NullMask = 0;
	}
}
