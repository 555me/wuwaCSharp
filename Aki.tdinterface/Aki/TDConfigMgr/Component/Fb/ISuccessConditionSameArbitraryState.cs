using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISuccessConditionSameArbitraryState : ITargetGearGroupSuccessContdion
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISuccessConditionSameArbitraryState Instance;

	public override ETargetGearGroupSuccessCondition Type => (ETargetGearGroupSuccessCondition)Instance.Type;

	public static ISuccessConditionSameArbitraryState Create(Aki.UniverseEditor.Interface.Fbs.Component.ISuccessConditionSameArbitraryState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISuccessConditionSameArbitraryState
		{
			Instance = instance.Value
		};
	}
}
