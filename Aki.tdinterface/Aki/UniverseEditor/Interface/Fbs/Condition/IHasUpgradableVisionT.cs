namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IHasUpgradableVisionT
{
	public EFormationRoleInfoType Type { get; set; }

	public EHasUpgradableVisionType Option { get; set; }

	public IHasUpgradableVisionT()
	{
		Type = EFormationRoleInfoType.RoleLevel;
		Option = EHasUpgradableVisionType.AnyRole;
	}
}
