namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractiveItemsFunctionT
{
	public EEnableFunctionType Type { get; set; }

	public bool Enable { get; set; }

	public IInteractiveItemsFunctionT()
	{
		Type = EEnableFunctionType.TeleportDungeon;
		Enable = false;
	}
}
