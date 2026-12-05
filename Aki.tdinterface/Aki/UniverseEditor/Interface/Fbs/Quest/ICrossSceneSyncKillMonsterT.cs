using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICrossSceneSyncKillMonsterT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int EntityBundleId { get; set; }

	public int PosEntityId { get; set; }

	public ICrossSceneSyncKillMonsterT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		EntityBundleId = 0;
		PosEntityId = 0;
	}
}
