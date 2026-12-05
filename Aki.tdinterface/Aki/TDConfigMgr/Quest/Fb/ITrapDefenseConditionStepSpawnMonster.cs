using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrapDefenseConditionStepSpawnMonster : ITrapDefenseConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepSpawnMonster Instance;

	public override ETrapDefenseConditionStep Type => (ETrapDefenseConditionStep)Instance.Type;

	public static ITrapDefenseConditionStepSpawnMonster Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepSpawnMonster? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefenseConditionStepSpawnMonster
		{
			Instance = instance.Value
		};
	}
}
