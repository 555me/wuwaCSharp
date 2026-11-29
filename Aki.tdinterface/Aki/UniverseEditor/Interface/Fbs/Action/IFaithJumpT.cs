namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFaithJumpT
{
	public ELeisureInteract Type { get; set; }

	public IFaithJumpT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
