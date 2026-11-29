using System;

namespace CSharpScript.Game.LevelGamePlay;

public class LevelPlayContext : GeneralContext
{
	public int LevelPlayId;

	public LevelPlayContext()
	{
		Type = EGeneralContextType.LevelPlay;
	}

	public override void Reset()
	{
		LevelPlayId = 0;
	}

	public static LevelPlayContext Create(int levelPlayId = 0, Nullable subType = null)
	{
		LevelPlayContext obj = GeneralContext.GetObj(EGeneralContextType.LevelPlay, subType, () => new LevelPlayContext()) as LevelPlayContext;
		obj.LevelPlayId = levelPlayId;
		return obj;
	}
}
