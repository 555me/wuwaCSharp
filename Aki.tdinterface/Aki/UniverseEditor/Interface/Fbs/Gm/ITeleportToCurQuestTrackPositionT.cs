namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ITeleportToCurQuestTrackPositionT
{
	public EGmCommand Type { get; set; }

	public int NodeId { get; set; }

	public int NodeIndex { get; set; }

	public byte NullMask { get; set; }

	public ITeleportToCurQuestTrackPositionT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		NodeId = 0;
		NodeIndex = 0;
		NullMask = 0;
	}
}
