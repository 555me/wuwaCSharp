using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerConditionStepBattle : IRoleTowerConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepBattle Instance;

	public override ERoleTowerConditionStep Type => (ERoleTowerConditionStep)Instance.Type;

	public static IRoleTowerConditionStepBattle Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepBattle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerConditionStepBattle
		{
			Instance = instance.Value
		};
	}
}
