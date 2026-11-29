namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IStopCombatOperationReplayT
{
	public EGmCommand Type { get; set; }

	public IStopCombatOperationReplayT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
