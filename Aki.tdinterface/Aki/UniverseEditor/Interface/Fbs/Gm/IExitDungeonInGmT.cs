namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IExitDungeonInGmT
{
	public EGmCommand Type { get; set; }

	public IExitDungeonInGmT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
