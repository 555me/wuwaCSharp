namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ITeleportToCurLevelPlayTrackPositionT
{
	public EGmCommand Type { get; set; }

	public int LevelPlayId { get; set; }

	public int NodeId { get; set; }

	public int NodeIndex { get; set; }

	public byte NullMask { get; set; }

	public ITeleportToCurLevelPlayTrackPositionT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		LevelPlayId = 0;
		NodeId = 0;
		NodeIndex = 0;
		NullMask = 0;
	}
}
