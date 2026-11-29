using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishKuroSimpleCombatKillMonsterT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int KuroSimpleCombatSpawnMonsterConfigId { get; set; }

	public byte NullMask { get; set; }

	public IFinishKuroSimpleCombatKillMonsterT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		KuroSimpleCombatSpawnMonsterConfigId = 0;
		NullMask = 0;
	}
}
