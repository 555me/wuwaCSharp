namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRideMotorcycleInteractT
{
	public ELeisureInteract Type { get; set; }

	public int MotorcycleEntityId { get; set; }

	public IRideMotorcycleInteractT()
	{
		Type = ELeisureInteract.CustomSkill;
		MotorcycleEntityId = 0;
	}
}
