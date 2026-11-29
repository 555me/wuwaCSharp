namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractPlayerDiractionToNpcT
{
	public EInteractPlayerDiractionType Type { get; set; }

	public IInteractPlayerDiractionToNpcT()
	{
		Type = EInteractPlayerDiractionType.Npc;
	}
}
