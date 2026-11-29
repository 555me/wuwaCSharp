namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IFinishCurrentLevelPlayNodeT
{
	public EGmCommand Type { get; set; }

	public int LevelPlayId { get; set; }

	public int NodeId { get; set; }

	public int NodeIndex { get; set; }

	public bool IsComplete { get; set; }

	public byte NullMask { get; set; }

	public IFinishCurrentLevelPlayNodeT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		LevelPlayId = 0;
		NodeId = 0;
		NodeIndex = 0;
		IsComplete = false;
		NullMask = 0;
	}
}
