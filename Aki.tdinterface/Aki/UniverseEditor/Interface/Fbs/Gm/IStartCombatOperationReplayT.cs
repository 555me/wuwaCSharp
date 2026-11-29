namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IStartCombatOperationReplayT
{
	public EGmCommand Type { get; set; }

	public string FileId { get; set; }

	public IStartCombatOperationReplayT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		FileId = null;
	}
}
