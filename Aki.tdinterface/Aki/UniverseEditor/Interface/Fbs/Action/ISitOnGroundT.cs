namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISitOnGroundT
{
	public ELeisureInteract Type { get; set; }

	public ISitOnGroundT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
