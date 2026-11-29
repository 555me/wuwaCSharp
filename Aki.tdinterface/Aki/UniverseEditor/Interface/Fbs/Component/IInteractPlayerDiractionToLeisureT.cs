namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractPlayerDiractionToLeisureT
{
	public EInteractPlayerDiractionType Type { get; set; }

	public int Begin { get; set; }

	public int End { get; set; }

	public IInteractPlayerDiractionToLeisureT()
	{
		Type = EInteractPlayerDiractionType.Npc;
		Begin = 0;
		End = 0;
	}
}
