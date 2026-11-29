namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class ICheckpointDisplayRoleT
{
	public ECheckpointDisplayType Type { get; set; }

	public int RoleId { get; set; }

	public ICheckpointDisplayRoleT()
	{
		Type = ECheckpointDisplayType.Role;
		RoleId = 0;
	}
}
