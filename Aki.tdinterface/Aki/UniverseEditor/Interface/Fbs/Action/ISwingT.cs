namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwingT
{
	public ELeisureInteract Type { get; set; }

	public string SwingDa { get; set; }

	public int EntityId { get; set; }

	public ISwingT()
	{
		Type = ELeisureInteract.CustomSkill;
		SwingDa = null;
		EntityId = 0;
	}
}
