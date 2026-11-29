using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerConditionStepLoadSubLevel : IRoleTowerConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepLoadSubLevel Instance;

	public override ERoleTowerConditionStep Type => (ERoleTowerConditionStep)Instance.Type;

	public static IRoleTowerConditionStepLoadSubLevel Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepLoadSubLevel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerConditionStepLoadSubLevel
		{
			Instance = instance.Value
		};
	}
}
