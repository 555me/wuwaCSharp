using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrapDefenseConditionStepPreview : ITrapDefenseConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepPreview Instance;

	public override ETrapDefenseConditionStep Type => (ETrapDefenseConditionStep)Instance.Type;

	public static ITrapDefenseConditionStepPreview Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseConditionStepPreview? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefenseConditionStepPreview
		{
			Instance = instance.Value
		};
	}
}
