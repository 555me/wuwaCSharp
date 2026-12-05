namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IUnlockAllExploreSkillT
{
	public EGmCommand Type { get; set; }

	public IUnlockAllExploreSkillT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
