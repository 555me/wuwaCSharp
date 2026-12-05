using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerConditionStepTeamUpgrade : IRoleTowerConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepTeamUpgrade Instance;

	public override ERoleTowerConditionStep Type => (ERoleTowerConditionStep)Instance.Type;

	public static IRoleTowerConditionStepTeamUpgrade Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerConditionStepTeamUpgrade? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerConditionStepTeamUpgrade
		{
			Instance = instance.Value
		};
	}
}
