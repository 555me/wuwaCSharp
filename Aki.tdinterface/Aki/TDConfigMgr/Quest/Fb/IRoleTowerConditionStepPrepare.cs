using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerConditionStepPrepare : IRoleTowerConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepPrepare Instance;

	public override ERoleTowerConditionStep Type => (ERoleTowerConditionStep)Instance.Type;

	public static IRoleTowerConditionStepPrepare Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepPrepare? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerConditionStepPrepare
		{
			Instance = instance.Value
		};
	}
}
