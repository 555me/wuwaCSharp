namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISuperCatapultT
{
	public ELeisureInteract Type { get; set; }

	public ICatapultParamT Param { get; set; }

	public ISuperCatapultT()
	{
		Type = ELeisureInteract.CustomSkill;
		Param = null;
	}
}
