using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerConditionStepSettle : IRoleTowerConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepSettle Instance;

	public override ERoleTowerConditionStep Type => (ERoleTowerConditionStep)Instance.Type;

	public static IRoleTowerConditionStepSettle Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepSettle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerConditionStepSettle
		{
			Instance = instance.Value
		};
	}
}
