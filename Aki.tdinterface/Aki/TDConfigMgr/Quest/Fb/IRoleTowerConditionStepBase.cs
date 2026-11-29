using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepBase Instance;

	public virtual ERoleTowerConditionStep Type => (ERoleTowerConditionStep)Instance.Type;

	public static IRoleTowerConditionStepBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerConditionStepBase
		{
			Instance = instance.Value
		};
	}
}
