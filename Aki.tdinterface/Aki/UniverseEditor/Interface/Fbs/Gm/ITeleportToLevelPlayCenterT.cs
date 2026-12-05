namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ITeleportToLevelPlayCenterT
{
	public EGmCommand Type { get; set; }

	public int LevelPlayId { get; set; }

	public ITeleportToLevelPlayCenterT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		LevelPlayId = 0;
	}
}
