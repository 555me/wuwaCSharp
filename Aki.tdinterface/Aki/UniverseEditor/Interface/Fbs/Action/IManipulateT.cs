namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IManipulateT
{
	public ELeisureInteract Type { get; set; }

	public int TargetEntityId { get; set; }

	public IManipulateT()
	{
		Type = ELeisureInteract.CustomSkill;
		TargetEntityId = 0;
	}
}
