namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGmGotoRogueRoomInGmT
{
	public EGmCommand Type { get; set; }

	public int RoomId { get; set; }

	public string RoomType { get; set; }

	public IGmGotoRogueRoomInGmT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		RoomId = 0;
		RoomType = null;
	}
}
