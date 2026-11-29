using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISuccessConditionCountDownState : ITargetGearGroupSuccessContdion
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISuccessConditionCountDownState Instance;

	public override ETargetGearGroupSuccessCondition Type => (ETargetGearGroupSuccessCondition)Instance.Type;

	public static ISuccessConditionCountDownState Create(Aki.UniverseEditor.Interface.Fbs.Component.ISuccessConditionCountDownState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISuccessConditionCountDownState
		{
			Instance = instance.Value
		};
	}
}
