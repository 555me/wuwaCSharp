namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IFinishCurrentTrackQuestNodeT
{
	public EGmCommand Type { get; set; }

	public int NodeId { get; set; }

	public int NodeIndex { get; set; }

	public bool IsComplete { get; set; }

	public byte NullMask { get; set; }

	public IFinishCurrentTrackQuestNodeT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		NodeId = 0;
		NodeIndex = 0;
		IsComplete = false;
		NullMask = 0;
	}
}
