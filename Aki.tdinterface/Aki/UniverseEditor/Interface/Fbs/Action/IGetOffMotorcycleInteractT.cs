namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGetOffMotorcycleInteractT
{
	public ELeisureInteract Type { get; set; }

	public IGetOffMotorcycleInteractT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
