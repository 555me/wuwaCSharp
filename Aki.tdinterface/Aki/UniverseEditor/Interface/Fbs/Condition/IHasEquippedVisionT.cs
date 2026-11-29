namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IHasEquippedVisionT
{
	public EFormationRoleInfoType Type { get; set; }

	public EHasEquippedVisionType Option { get; set; }

	public IHasEquippedVisionT()
	{
		Type = EFormationRoleInfoType.RoleLevel;
		Option = EHasEquippedVisionType.AnyRole;
	}
}
