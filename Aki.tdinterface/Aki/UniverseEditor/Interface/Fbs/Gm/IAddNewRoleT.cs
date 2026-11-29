namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IAddNewRoleT
{
	public EGmCommand Type { get; set; }

	public int RoleId { get; set; }

	public IAddNewRoleT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		RoleId = 0;
	}
}
