namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ITeleportToCurDungeonTrackPositionT
{
	public EGmCommand Type { get; set; }

	public int NodeId { get; set; }

	public int NodeIndex { get; set; }

	public byte NullMask { get; set; }

	public ITeleportToCurDungeonTrackPositionT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		NodeId = 0;
		NodeIndex = 0;
		NullMask = 0;
	}
}
