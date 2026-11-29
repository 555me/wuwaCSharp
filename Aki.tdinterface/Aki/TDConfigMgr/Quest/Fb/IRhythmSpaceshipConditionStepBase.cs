using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRhythmSpaceshipConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRhythmSpaceshipConditionStepBase Instance;

	public virtual ERhythmSpaceshipConditionStep Type => (ERhythmSpaceshipConditionStep)Instance.Type;

	public static IRhythmSpaceshipConditionStepBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRhythmSpaceshipConditionStepBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRhythmSpaceshipConditionStepBase
		{
			Instance = instance.Value
		};
	}
}
