namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IWeaponLevelTypeT
{
	public EWeaponLevelType Type { get; set; }

	public IWeaponLevelTypeT()
	{
		Type = EWeaponLevelType.SpecifyRole;
	}
}
