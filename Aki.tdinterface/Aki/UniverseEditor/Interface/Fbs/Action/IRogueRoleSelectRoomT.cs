namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRogueRoleSelectRoomT
{
	public ERogueSelectRoomType Type { get; set; }

	public IRogueRoleSelectRoomT()
	{
		Type = ERogueSelectRoomType.Role;
	}
}
