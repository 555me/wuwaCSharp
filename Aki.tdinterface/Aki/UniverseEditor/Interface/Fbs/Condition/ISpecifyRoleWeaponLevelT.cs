namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISpecifyRoleWeaponLevelT
{
	public EWeaponLevelType Type { get; set; }

	public int Index { get; set; }

	public ECompare Compare { get; set; }

	public int Level { get; set; }

	public ISpecifyRoleWeaponLevelT()
	{
		Type = EWeaponLevelType.SpecifyRole;
		Index = 0;
		Compare = ECompare.Eq;
		Level = 0;
	}
}
