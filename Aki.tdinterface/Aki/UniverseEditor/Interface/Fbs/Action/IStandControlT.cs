namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStandControlT
{
	public ELeisureInteract Type { get; set; }

	public IStandControlT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
