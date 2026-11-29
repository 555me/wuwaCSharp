namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ISkipToInstanceDungeonNodeT
{
	public EGmCommand Type { get; set; }

	public int ChildQuestId { get; set; }

	public bool IsTeleport { get; set; }

	public bool IsFastMode { get; set; }

	public ISkipToInstanceDungeonNodeT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		ChildQuestId = 0;
		IsTeleport = false;
		IsFastMode = false;
	}
}
