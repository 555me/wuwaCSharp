namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGetAllGraduatedWeaponT
{
	public EGmCommand Type { get; set; }

	public IGetAllGraduatedWeaponT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
