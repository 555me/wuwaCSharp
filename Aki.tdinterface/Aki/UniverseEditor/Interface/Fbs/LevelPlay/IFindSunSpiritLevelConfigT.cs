namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IFindSunSpiritLevelConfigT
{
	public IFindSunSpiritGridConfigT GridConfig { get; set; }

	public int MaxJumpHeight { get; set; }

	public int MaxTimes { get; set; }

	public byte NullMask { get; set; }

	public IFindSunSpiritLevelConfigT()
	{
		GridConfig = null;
		MaxJumpHeight = 0;
		MaxTimes = 0;
		NullMask = 0;
	}
}
