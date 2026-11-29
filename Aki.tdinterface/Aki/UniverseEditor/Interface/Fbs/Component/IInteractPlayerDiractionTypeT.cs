namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractPlayerDiractionTypeT
{
	public EInteractPlayerDiractionType Type { get; set; }

	public IInteractPlayerDiractionTypeT()
	{
		Type = EInteractPlayerDiractionType.Npc;
	}
}
