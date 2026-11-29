namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ISkipToLevelPlayNodeT
{
	public EGmCommand Type { get; set; }

	public int LevelPlayId { get; set; }

	public int ChildQuestId { get; set; }

	public bool IsTeleport { get; set; }

	public ISkipToLevelPlayNodeT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		LevelPlayId = 0;
		ChildQuestId = 0;
		IsTeleport = false;
	}
}
