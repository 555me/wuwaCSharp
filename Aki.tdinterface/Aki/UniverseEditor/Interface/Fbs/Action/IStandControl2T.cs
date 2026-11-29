namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStandControl2T
{
	public ELeisureInteract Type { get; set; }

	public IStandControl2T()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
