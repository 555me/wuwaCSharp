namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGmSetLevelPlayUpdateForceT
{
	public EGmCommand Type { get; set; }

	public int LevelPlayId { get; set; }

	public bool IsTeleport { get; set; }

	public IGmSetLevelPlayUpdateForceT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		LevelPlayId = 0;
		IsTeleport = false;
	}
}
