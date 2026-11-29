using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrapDefenseConditionStepMapChange : ITrapDefenseConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepMapChange Instance;

	public override ETrapDefenseConditionStep Type => (ETrapDefenseConditionStep)Instance.Type;

	public static ITrapDefenseConditionStepMapChange Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepMapChange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefenseConditionStepMapChange
		{
			Instance = instance.Value
		};
	}
}
