using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrapDefenseConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepBase Instance;

	public virtual ETrapDefenseConditionStep Type => (ETrapDefenseConditionStep)Instance.Type;

	public static ITrapDefenseConditionStepBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefenseConditionStepBase
		{
			Instance = instance.Value
		};
	}
}
