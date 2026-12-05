namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IFormationRoleInfoTypeT
{
	public EFormationRoleInfoType Type { get; set; }

	public IFormationRoleInfoTypeT()
	{
		Type = EFormationRoleInfoType.RoleLevel;
	}
}
