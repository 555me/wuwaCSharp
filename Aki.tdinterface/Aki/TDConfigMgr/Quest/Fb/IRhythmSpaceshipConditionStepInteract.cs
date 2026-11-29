using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRhythmSpaceshipConditionStepInteract : IRhythmSpaceshipConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRhythmSpaceshipConditionStepInteract Instance;

	public override ERhythmSpaceshipConditionStep Type => (ERhythmSpaceshipConditionStep)Instance.Type;

	public static IRhythmSpaceshipConditionStepInteract Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRhythmSpaceshipConditionStepInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRhythmSpaceshipConditionStepInteract
		{
			Instance = instance.Value
		};
	}
}
