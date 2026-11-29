namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IWeaponLevelT
{
	public EFormationRoleInfoType Type { get; set; }

	public ISpecifyRoleWeaponLevelT Option { get; set; }

	public IWeaponLevelT()
	{
		Type = EFormationRoleInfoType.RoleLevel;
		Option = null;
	}
}
