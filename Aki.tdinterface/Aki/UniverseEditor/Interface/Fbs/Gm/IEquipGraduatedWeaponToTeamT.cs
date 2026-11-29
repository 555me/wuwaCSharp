namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IEquipGraduatedWeaponToTeamT
{
	public EGmCommand Type { get; set; }

	public IEquipGraduatedWeaponToTeamT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
