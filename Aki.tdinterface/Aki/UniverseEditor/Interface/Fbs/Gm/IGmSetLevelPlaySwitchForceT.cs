namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGmSetLevelPlaySwitchForceT
{
	public EGmCommand Type { get; set; }

	public int LevelPlayId { get; set; }

	public bool IsOpen { get; set; }

	public IGmSetLevelPlaySwitchForceT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		LevelPlayId = 0;
		IsOpen = false;
	}
}
