namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorSoarInteractT
{
	public ELeisureInteract Type { get; set; }

	public IMotorSoarInteractT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
