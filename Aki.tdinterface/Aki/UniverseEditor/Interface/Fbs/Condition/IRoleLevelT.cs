namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IRoleLevelT
{
	public EFormationRoleInfoType Type { get; set; }

	public ISpecifyRoleLevelT Option { get; set; }

	public IRoleLevelT()
	{
		Type = EFormationRoleInfoType.RoleLevel;
		Option = null;
	}
}
