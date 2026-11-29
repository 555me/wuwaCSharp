namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantTriggerRoleStateT
{
	public EGiantTriggerType Type { get; set; }

	public EGiantRoleState RoleState { get; set; }

	public IGiantTriggerRoleStateT()
	{
		Type = EGiantTriggerType.RoleState;
		RoleState = EGiantRoleState.Death;
	}
}
