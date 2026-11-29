namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ISetEquippedWeaponToGraduateT
{
	public EGmCommand Type { get; set; }

	public ISetEquippedWeaponToGraduateT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
