using System;

namespace CSharpScript.Game.LevelGamePlay;

public class GmLevelActionContext : GeneralContext
{
	public GmLevelActionContext()
	{
		Type = EGeneralContextType.GmLevelAction;
	}

	public override void Reset()
	{
	}

	public static GmLevelActionContext Create(Nullable subType = null)
	{
		return GeneralContext.GetObj(EGeneralContextType.GmLevelAction, subType, () => new GmLevelActionContext()) as GmLevelActionContext;
	}
}
