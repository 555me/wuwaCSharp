namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableFunctionT
{
	public EEnableFunctionType Type { get; set; }

	public IEnableFunctionT()
	{
		Type = EEnableFunctionType.TeleportDungeon;
	}
}
