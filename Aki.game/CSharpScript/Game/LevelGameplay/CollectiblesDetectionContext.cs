using System;

namespace CSharpScript.Game.LevelGamePlay;

public class CollectiblesDetectionContext : GeneralContext
{
	public CollectiblesDetectionContext()
	{
		Type = EGeneralContextType.CollectiblesDetection;
	}

	public static CollectiblesDetectionContext Create(Nullable subType = null)
	{
		return (CollectiblesDetectionContext)GeneralContext.GetObj(EGeneralContextType.CollectiblesDetection, subType, () => new CollectiblesDetectionContext());
	}
}
