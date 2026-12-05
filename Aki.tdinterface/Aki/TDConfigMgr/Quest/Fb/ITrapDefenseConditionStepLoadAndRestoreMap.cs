using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrapDefenseConditionStepLoadAndRestoreMap : ITrapDefenseConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepLoadAndRestoreMap Instance;

	public override ETrapDefenseConditionStep Type => (ETrapDefenseConditionStep)Instance.Type;

	public static ITrapDefenseConditionStepLoadAndRestoreMap Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepLoadAndRestoreMap? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefenseConditionStepLoadAndRestoreMap
		{
			Instance = instance.Value
		};
	}
}
