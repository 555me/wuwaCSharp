namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRogueSelectRoomTypeT
{
	public ERogueSelectRoomType Type { get; set; }

	public IRogueSelectRoomTypeT()
	{
		Type = ERogueSelectRoomType.Role;
	}
}
